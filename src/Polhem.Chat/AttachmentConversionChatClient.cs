using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Microsoft.Extensions.AI;

namespace Polhem.Chat;

/// <summary>
/// A <see cref="DelegatingChatClient"/> that sends each attachment of a user message as the model takes it: as it is
/// when the model takes its type, converted by one of the <see cref="ChatAttachmentConversionOptions.Converters"/>
/// otherwise.
/// </summary>
/// <remarks>
/// <para>
/// Attachments are converted when a request is sent, and the messages the caller passed are not changed, so the
/// conversation keeps the original files. A conversation that moves to a model that takes a type sends it as it is
/// again. Every request carries the whole history, so attachments of earlier messages are converted too; the client
/// keeps recent conversions to avoid converting the same file for every request.
/// </para>
/// <para>
/// Add it to a pipeline with <c>ChatClientBuilder.Use</c>:
/// <c>builder.Use(inner =&gt; new AttachmentConversionChatClient(inner, options))</c>.
/// </para>
/// </remarks>
public sealed class AttachmentConversionChatClient : DelegatingChatClient
{
    // How many conversions are kept. A conversation rarely holds more files than this.
    private const int CacheCapacity = 32;

    private readonly ChatAttachmentConversionOptions _options;
    private readonly Lock _cacheLock = new();
    private readonly LinkedList<(CacheKey Key, IList<AIContent> Contents)> _recent = new();
    private readonly Dictionary<CacheKey, LinkedListNode<(CacheKey Key, IList<AIContent> Contents)>> _cache = [];

    /// <summary>Initializes a new instance of the <see cref="AttachmentConversionChatClient"/> class.</summary>
    /// <param name="innerClient">The client that sends the converted messages to the model.</param>
    /// <param name="options">Which types the model takes and the converters for the others.</param>
    public AttachmentConversionChatClient(IChatClient innerClient, ChatAttachmentConversionOptions options)
        : base(innerClient)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
    }

    /// <inheritdoc />
    /// <exception cref="ChatAttachmentNotSupportedException">
    /// An attachment the model does not take could not be converted, and <see cref="ChatAttachmentConversionOptions.UnconvertibleAttachments"/>
    /// is <see cref="UnconvertibleAttachmentHandling.Reject"/>, or a converter could not read it.
    /// </exception>
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var converted = await ConvertAsync(messages, cancellationToken).ConfigureAwait(false);
        return await base.GetResponseAsync(converted, options, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    /// <exception cref="ChatAttachmentNotSupportedException">
    /// An attachment the model does not take could not be converted, and <see cref="ChatAttachmentConversionOptions.UnconvertibleAttachments"/>
    /// is <see cref="UnconvertibleAttachmentHandling.Reject"/>, or a converter could not read it.
    /// </exception>
    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var converted = await ConvertAsync(messages, cancellationToken).ConfigureAwait(false);
        await foreach (var update in base.GetStreamingResponseAsync(converted, options, cancellationToken).ConfigureAwait(false))
        {
            yield return update;
        }
    }

    private async Task<IEnumerable<ChatMessage>> ConvertAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(messages);
        var list = messages as IList<ChatMessage> ?? [.. messages];
        List<ChatMessage>? result = null;
        for (var i = 0; i < list.Count; i++)
        {
            var message = list[i];
            if (message.Role == ChatRole.User
                && message.Contents.Any(content => content is DataContent data && !_options.Accepts(data.MediaType)))
            {
                result ??= [.. list.Take(i)];
                var copy = message.Clone();
                copy.Contents = await ConvertContentsAsync(message.Contents, cancellationToken).ConfigureAwait(false);
                result.Add(copy);
            }
            else
            {
                result?.Add(message);
            }
        }

        return result ?? list;
    }

    private async Task<IList<AIContent>> ConvertContentsAsync(IList<AIContent> contents, CancellationToken cancellationToken)
    {
        var converted = new List<AIContent>(contents.Count);
        foreach (var content in contents)
        {
            if (content is not DataContent data || _options.Accepts(data.MediaType))
            {
                converted.Add(content);
            }
            else if (_options.FindConverter(data.MediaType) is { } converter)
            {
                converted.AddRange(await ConvertAsync(converter, data, cancellationToken).ConfigureAwait(false));
            }
            else if (_options.UnconvertibleAttachments == UnconvertibleAttachmentHandling.Reject)
            {
                throw new ChatAttachmentNotSupportedException(
                    data.MediaType,
                    data.Name,
                    $"The model does not take attachments of the type '{data.MediaType}', and no converter takes them.");
            }
        }

        return converted;
    }

    private async Task<IList<AIContent>> ConvertAsync(IChatAttachmentConverter converter, DataContent data, CancellationToken cancellationToken)
    {
        var key = new CacheKey(converter, data.MediaType, data.Name, Convert.ToHexString(SHA256.HashData(data.Data.Span)));
        lock (_cacheLock)
        {
            if (_cache.TryGetValue(key, out var node))
            {
                _recent.Remove(node);
                _recent.AddFirst(node);
                return node.Value.Contents;
            }
        }

        // NOTE: Converting outside the lock may convert one file twice when two requests race; both results are the
        // same, and the lock is never held across a converter's await.
        var contents = await converter.ConvertAsync(data, cancellationToken).ConfigureAwait(false);
        lock (_cacheLock)
        {
            if (!_cache.ContainsKey(key))
            {
                _cache[key] = _recent.AddFirst((key, contents));
                if (_cache.Count > CacheCapacity)
                {
                    _cache.Remove(_recent.Last!.Value.Key);
                    _recent.RemoveLast();
                }
            }
        }

        return contents;
    }

    private readonly record struct CacheKey(IChatAttachmentConverter Converter, string MediaType, string? Name, string Hash);
}
