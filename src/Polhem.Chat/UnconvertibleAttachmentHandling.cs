namespace Polhem.Chat;

/// <summary>What <see cref="AttachmentConversionChatClient"/> does with an attachment the model does not take and no converter takes.</summary>
public enum UnconvertibleAttachmentHandling
{
    /// <summary>Fails the request with <see cref="ChatAttachmentNotSupportedException"/>.</summary>
    Reject,

    /// <summary>Leaves the attachment out of the request.</summary>
    Omit,
}
