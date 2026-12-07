using Microsoft.Extensions.AI;

namespace Polhem.Chat;

/// <summary>
/// Turns an attachment of a type the model does not take into content it does, such as a PDF into its text.
/// <see cref="AttachmentConversionChatClient"/> asks a converter only for attachments the model does not take.
/// </summary>
/// <remarks>
/// The content a converter returns comes from a file from outside, and a model may follow instructions written in it,
/// as it may in the attachment itself.
/// </remarks>
public interface IChatAttachmentConverter
{
    /// <summary>
    /// Gets the media types the converter takes, such as <c>application/pdf</c>. A type may end in <c>/*</c> to take every
    /// subtype, as <c>text/*</c> does.
    /// </summary>
    IReadOnlyCollection<string> MediaTypes { get; }

    /// <summary>Converts an attachment into the content sent in its place.</summary>
    /// <param name="attachment">An attachment of one of the <see cref="MediaTypes"/>.</param>
    /// <param name="cancellationToken">Cancels the conversion.</param>
    /// <returns>The content sent in place of the attachment, usually one <see cref="TextContent"/>.</returns>
    /// <exception cref="ChatAttachmentNotSupportedException">The attachment holds nothing the converter can read.</exception>
    ValueTask<IList<AIContent>> ConvertAsync(DataContent attachment, CancellationToken cancellationToken);
}
