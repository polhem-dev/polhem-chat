namespace Polhem.Chat;

/// <summary>
/// What <see cref="AttachmentConversionChatClient"/> does with the attachments of user messages: which types the model
/// takes as they are, and which converters turn the others into content it takes.
/// </summary>
/// <remarks>
/// The converters can be the same for every model: a converter runs only for attachments the model does not take, so a
/// model that reads PDF receives the PDF and one that does not receives its text. Only <see cref="Accepts"/> differs
/// between models.
/// </remarks>
public sealed class ChatAttachmentConversionOptions
{
    private Func<string, bool> _accepts = static _ => true;

    /// <summary>
    /// Gets or sets whether the model takes an attachment of a media type as it is. It is asked for every request, so it
    /// may follow what the model can do at the moment. The default takes every type, which converts nothing.
    /// </summary>
    public Func<string, bool> Accepts
    {
        get => _accepts;
        set => _accepts = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>Gets the converters, asked in order; the first that takes an attachment's type converts it.</summary>
    public IList<IChatAttachmentConverter> Converters { get; } = [];

    /// <summary>
    /// Gets or sets what happens to an attachment the model does not take and no converter takes. The default is
    /// <see cref="UnconvertibleAttachmentHandling.Reject"/>.
    /// </summary>
    public UnconvertibleAttachmentHandling UnconvertibleAttachments { get; set; } = UnconvertibleAttachmentHandling.Reject;

    /// <summary>
    /// Reports whether an attachment of a media type reaches the model, as it is or converted. An application uses it to
    /// choose the types the user may attach, for example in <see cref="ChatAttachmentLimits.AllowedMediaTypes"/>.
    /// </summary>
    /// <param name="mediaType">The media type, such as <c>application/pdf</c>.</param>
    /// <returns><see langword="true"/> when the model takes the type or a converter does.</returns>
    public bool CanAttach(string mediaType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaType);
        return Accepts(mediaType) || FindConverter(mediaType) is not null;
    }

    internal IChatAttachmentConverter? FindConverter(string mediaType) =>
        Converters.FirstOrDefault(converter => converter.MediaTypes.Any(pattern => MediaTypePattern.Matches(pattern, mediaType)));
}
