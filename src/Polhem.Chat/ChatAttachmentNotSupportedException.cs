namespace Polhem.Chat;

/// <summary>An attachment could not be sent in a form the model takes.</summary>
public sealed class ChatAttachmentNotSupportedException : NotSupportedException
{
    /// <summary>Initializes a new instance of the <see cref="ChatAttachmentNotSupportedException"/> class.</summary>
    public ChatAttachmentNotSupportedException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChatAttachmentNotSupportedException"/> class.</summary>
    /// <param name="message">The message.</param>
    public ChatAttachmentNotSupportedException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChatAttachmentNotSupportedException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ChatAttachmentNotSupportedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ChatAttachmentNotSupportedException"/> class.</summary>
    /// <param name="mediaType">The media type of the attachment.</param>
    /// <param name="fileName">The name of the attachment's file, when it has one.</param>
    /// <param name="message">The message.</param>
    public ChatAttachmentNotSupportedException(string mediaType, string? fileName, string message)
        : base(message)
    {
        MediaType = mediaType;
        FileName = fileName;
    }

    /// <summary>Gets the media type of the attachment, when it is known.</summary>
    public string? MediaType { get; }

    /// <summary>Gets the name of the attachment's file, when it has one.</summary>
    public string? FileName { get; }
}
