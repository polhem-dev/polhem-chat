using System.Text;
using Microsoft.Extensions.AI;

namespace Polhem.Chat.UnitTests;

/// <summary>Attachments the model does not take, converted when a request is sent.</summary>
public class AttachmentConversionTests
{
    private static readonly byte[] s_pdf = Encoding.ASCII.GetBytes("%PDF-1.7\n%...");

    private static DataContent Pdf(string name = "paper.pdf") => new(s_pdf, ChatAttachmentLimits.Pdf) { Name = name };

    private static DataContent Png() => new(AttachmentTests.Png, ChatAttachmentLimits.Png) { Name = "photo.png" };

    private static DataContent Markdown(string text, string name = "notes.md") =>
        new(Encoding.UTF8.GetBytes(text), ChatAttachmentLimits.Markdown) { Name = name };

    private static ScriptedChatClient Model() => new(ScriptedChatClient.Text("OK"));

    private static ChatAttachmentConversionOptions TakesPicturesOnly(params IChatAttachmentConverter[] converters)
    {
        var options = new ChatAttachmentConversionOptions { Accepts = type => type.StartsWith("image/", StringComparison.Ordinal) };
        foreach (var converter in converters)
        {
            options.Converters.Add(converter);
        }

        return options;
    }

    private static async Task<List<ChatMessage>> SendAsync(ScriptedChatClient model, ChatAttachmentConversionOptions options, params ChatMessage[] messages)
    {
        using var client = new AttachmentConversionChatClient(model, options);
        await foreach (var update in client.GetStreamingResponseAsync(messages))
        {
            Assert.NotNull(update);
        }

        return model.Requests[^1];
    }

    [Fact(DisplayName = "An attachment the model takes is sent as it is, and a message without one is the same object")]
    public async Task Accepted_IsSentAsItIs()
    {
        var model = Model();
        var plain = new ChatMessage(ChatRole.User, "Hi");
        var withPicture = new ChatMessage(ChatRole.User, [new TextContent("What is it?"), Png()]);

        var sent = await SendAsync(model, TakesPicturesOnly(new FakePdfConverter()), plain, withPicture);

        Assert.Same(plain, sent[0]);
        Assert.Same(withPicture, sent[1]);
    }

    [Fact(DisplayName = "An attachment the model does not take is replaced by the converter's content, in its place")]
    public async Task NotAccepted_IsConverted()
    {
        var model = Model();
        var message = new ChatMessage(ChatRole.User, [new TextContent("Summarize"), Pdf(), new TextContent("briefly.")]);

        var sent = await SendAsync(model, TakesPicturesOnly(new FakePdfConverter()), message);

        Assert.Equal(["Summarize", "text of paper.pdf", "briefly."], sent[0].Contents.Select(c => ((TextContent)c).Text));
    }

    [Fact(DisplayName = "The caller's messages keep their original attachments")]
    public async Task Originals_AreNotChanged()
    {
        var pdf = Pdf();
        var message = new ChatMessage(ChatRole.User, [new TextContent("Read"), pdf]) { MessageId = "m1" };

        var sent = await SendAsync(Model(), TakesPicturesOnly(new FakePdfConverter()), message);

        Assert.Same(pdf, message.Contents[1]);
        Assert.NotSame(message, sent[0]);
        Assert.Equal("m1", sent[0].MessageId);
    }

    [Fact(DisplayName = "Attachments of earlier user messages are converted too, and other roles are left alone")]
    public async Task History_IsConverted()
    {
        var model = Model();
        var assistant = new ChatMessage(ChatRole.Assistant, [new TextContent("Here it is"), Pdf("reply.pdf")]);

        var sent = await SendAsync(
            model,
            TakesPicturesOnly(new FakePdfConverter()),
            new ChatMessage(ChatRole.User, [Pdf()]),
            assistant,
            new ChatMessage(ChatRole.User, "And the second page?"));

        Assert.Equal("text of paper.pdf", Assert.IsType<TextContent>(Assert.Single(sent[0].Contents)).Text);
        Assert.Same(assistant, sent[1]);
    }

    [Fact(DisplayName = "Without a converter an attachment the model does not take is rejected with its type and name")]
    public async Task Unconvertible_IsRejected()
    {
        var model = Model();

        var error = await Assert.ThrowsAsync<ChatAttachmentNotSupportedException>(
            () => SendAsync(model, TakesPicturesOnly(), new ChatMessage(ChatRole.User, [Pdf()])));

        Assert.Equal(ChatAttachmentLimits.Pdf, error.MediaType);
        Assert.Equal("paper.pdf", error.FileName);
        Assert.Empty(model.Requests);
    }

    [Fact(DisplayName = "With Omit an attachment no converter takes is left out")]
    public async Task Unconvertible_IsOmitted()
    {
        var options = TakesPicturesOnly();
        options.UnconvertibleAttachments = UnconvertibleAttachmentHandling.Omit;

        var sent = await SendAsync(Model(), options, new ChatMessage(ChatRole.User, [new TextContent("Read"), Pdf()]));

        Assert.Equal("Read", Assert.IsType<TextContent>(Assert.Single(sent[0].Contents)).Text);
    }

    [Fact(DisplayName = "GetResponseAsync converts the same way as streaming")]
    public async Task Response_Converts()
    {
        var inner = new RecordingClient();
        using var client = new AttachmentConversionChatClient(inner, TakesPicturesOnly(new FakePdfConverter()));

        await client.GetResponseAsync([new ChatMessage(ChatRole.User, [Pdf()])]);

        Assert.Equal("text of paper.pdf", inner.Messages![0].Text);
    }

    [Fact(DisplayName = "The same file is converted once across requests")]
    public async Task Conversions_AreKept()
    {
        var converter = new FakePdfConverter();
        var model = Model();
        using var client = new AttachmentConversionChatClient(model, TakesPicturesOnly(converter));
        var history = new List<ChatMessage> { new(ChatRole.User, [Pdf()]) };

        await foreach (var _ in client.GetStreamingResponseAsync(history))
        {
        }

        history.Add(new ChatMessage(ChatRole.Assistant, "A paper."));
        history.Add(new ChatMessage(ChatRole.User, [Pdf()]));
        await foreach (var _ in client.GetStreamingResponseAsync(history))
        {
        }

        Assert.Equal(1, converter.Calls);
    }

    [Fact(DisplayName = "Accepts is asked for every request, so it can follow what the model can do now")]
    public async Task Accepts_IsAskedEachTime()
    {
        var readsPdf = false;
        var options = new ChatAttachmentConversionOptions { Accepts = type => readsPdf || type != ChatAttachmentLimits.Pdf };
        options.Converters.Add(new FakePdfConverter());
        var model = Model();

        var first = await SendAsync(model, options, new ChatMessage(ChatRole.User, [Pdf()]));
        readsPdf = true;
        var second = await SendAsync(model, options, new ChatMessage(ChatRole.User, [Pdf()]));

        Assert.IsType<TextContent>(first[0].Contents[0]);
        Assert.IsType<DataContent>(second[0].Contents[0]);
    }

    [Fact(DisplayName = "CanAttach is true for a type the model takes or a converter takes, matching subtypes and parameters")]
    public void CanAttach_CoversAcceptedAndConvertible()
    {
        var options = TakesPicturesOnly(new ChatTextFileConverter());

        Assert.True(options.CanAttach(ChatAttachmentLimits.Png));
        Assert.True(options.CanAttach("text/markdown"));
        Assert.True(options.CanAttach("TEXT/csv; charset=utf-8"));
        Assert.True(options.CanAttach("application/json"));
        Assert.False(options.CanAttach(ChatAttachmentLimits.Pdf));
        Assert.True(new ChatAttachmentConversionOptions().CanAttach(ChatAttachmentLimits.Pdf));
    }

    [Fact(DisplayName = "The converters are asked in order and the first that takes the type converts it")]
    public async Task FirstConverter_Wins()
    {
        var first = new FakePdfConverter("first");
        var second = new FakePdfConverter("second");

        var sent = await SendAsync(Model(), TakesPicturesOnly(first, second), new ChatMessage(ChatRole.User, [Pdf()]));

        Assert.Equal("first of paper.pdf", sent[0].Text);
        Assert.Equal(0, second.Calls);
    }

    [Fact(DisplayName = "The text file converter wraps the text in a file element with the escaped name and drops a byte order mark")]
    public async Task TextFile_IsWrapped()
    {
        var converter = new ChatTextFileConverter();
        var bom = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(Encoding.UTF8.GetBytes("# Title")).ToArray();

        var markdown = await converter.ConvertAsync(Markdown("# Title\nBody", "a\"<b>.md"), CancellationToken.None);
        var withBom = await converter.ConvertAsync(new DataContent(bom, "text/plain"), CancellationToken.None);

        Assert.Equal("<file name=\"a&quot;&lt;b&gt;.md\">\n# Title\nBody\n</file>", ((TextContent)markdown.Single()).Text);
        Assert.Equal("<file name=\"attachment\">\n# Title\n</file>", ((TextContent)withBom.Single()).Text);
    }

    [Fact(DisplayName = "The text file converter rejects a file that is not UTF-8")]
    public async Task TextFile_NotUtf8_IsRejected()
    {
        var file = new DataContent(new byte[] { 0xFF, 0xFE, 0x41 }, "text/plain") { Name = "a.txt" };

        await Assert.ThrowsAsync<ChatAttachmentNotSupportedException>(
            async () => await new ChatTextFileConverter().ConvertAsync(file, CancellationToken.None));
    }

    [Fact(DisplayName = "The options refuse a null Accepts and the client refuses null options")]
    public void Arguments_AreChecked()
    {
        Assert.Throws<ArgumentNullException>(() => new ChatAttachmentConversionOptions { Accepts = null! });
        Assert.Throws<ArgumentNullException>(() => new AttachmentConversionChatClient(Model(), null!));
    }

    private sealed class FakePdfConverter(string prefix = "text") : IChatAttachmentConverter
    {
        public int Calls { get; private set; }

        public IReadOnlyCollection<string> MediaTypes { get; } = [ChatAttachmentLimits.Pdf];

        public ValueTask<IList<AIContent>> ConvertAsync(DataContent attachment, CancellationToken cancellationToken)
        {
            Calls++;
            return ValueTask.FromResult<IList<AIContent>>([new TextContent($"{prefix} of {attachment.Name}")]);
        }
    }

    private sealed class RecordingClient : IChatClient
    {
        public List<ChatMessage>? Messages { get; private set; }

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Messages = [.. messages];
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "OK")));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose()
        {
        }
    }
}
