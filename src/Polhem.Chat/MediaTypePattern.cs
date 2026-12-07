namespace Polhem.Chat;

/// <summary>Compares media types the way <see cref="IChatAttachmentConverter.MediaTypes"/> lists them.</summary>
internal static class MediaTypePattern
{
    /// <summary>Gets the media type without its parameters, such as <c>text/plain</c> for <c>text/plain; charset=utf-8</c>.</summary>
    public static string Essence(string mediaType) => mediaType.Split(';', 2)[0].Trim();

    /// <summary>Whether <paramref name="mediaType"/> is <paramref name="pattern"/>, or one of its subtypes when it ends in <c>/*</c>.</summary>
    public static bool Matches(string pattern, string mediaType)
    {
        var type = Essence(mediaType);
        return pattern.EndsWith("/*", StringComparison.Ordinal)
            ? type.StartsWith(pattern[..^1], StringComparison.OrdinalIgnoreCase)
            : string.Equals(Essence(pattern), type, StringComparison.OrdinalIgnoreCase);
    }
}
