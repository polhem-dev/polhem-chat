using System.Security;
using System.Text;
using Microsoft.Extensions.AI;

namespace Polhem.Chat;

/// <summary>
/// Sends a text file (<c>text/*</c> or <c>application/json</c>) as text, for models that take no text attachments. The
/// file is read as UTF-8 and wrapped in a <c>file</c> element that gives its name.
/// </summary>
public sealed class ChatTextFileConverter : IChatAttachmentConverter
{
    private static readonly UTF8Encoding s_strictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <inheritdoc />
    public IReadOnlyCollection<string> MediaTypes { get; } = ["text/*", "application/json"];

    /// <inheritdoc />
    public ValueTask<IList<AIContent>> ConvertAsync(DataContent attachment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        string text;
        try
        {
            text = s_strictUtf8.GetString(attachment.Data.Span).TrimStart('﻿');
        }
        catch (DecoderFallbackException ex)
        {
            throw new ChatAttachmentNotSupportedException(
                $"The file '{attachment.Name}' of the type '{attachment.MediaType}' is not UTF-8 text.", ex);
        }

        var name = SecurityElement.Escape(attachment.Name ?? "attachment");
        return ValueTask.FromResult<IList<AIContent>>([new TextContent($"<file name=\"{name}\">\n{text}\n</file>")]);
    }
}
