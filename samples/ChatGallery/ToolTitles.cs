using System.Globalization;
using Microsoft.Extensions.AI;

namespace ChatGallery;

/// <summary>The titles of the tool cards, and the languages the gallery offers.</summary>
public static class ToolTitles
{
    public const string CurrentTimeTool = "get_current_time";

    public static CultureInfo English { get; } = CultureInfo.GetCultureInfo("en");

    public static CultureInfo TraditionalChinese { get; } = CultureInfo.GetCultureInfo("zh-Hant");

    public static CultureInfo SimplifiedChinese { get; } = CultureInfo.GetCultureInfo("zh-Hans");

    public static CultureInfo Japanese { get; } = CultureInfo.GetCultureInfo("ja");

    /// <summary>Gets the languages in the order of the gallery's language box.</summary>
    public static IReadOnlyList<CultureInfo> Languages { get; } = [English, TraditionalChinese, SimplifiedChinese, Japanese];

    /// <summary>The title of a tool card, which the application provides instead of the tool's name.</summary>
    public static string? Describe(FunctionCallContent call) => call.Name switch
    {
        DemoReplies.WeatherTool when call.Arguments?.TryGetValue("city", out var city) == true => "Weather forecast: " + city,
        CurrentTimeTool => "Current time",
        DemoTools.DeleteNotesTool when call.Arguments?.TryGetValue("folder", out var folder) == true => "Delete the notes in " + folder,
        _ => null,
    };

    /// <summary>
    /// Returns the gallery language a culture belongs to: Traditional Chinese for the <c>zh-Hant</c> family, Simplified
    /// Chinese for the <c>zh-Hans</c> family, Japanese for the <c>ja</c> family, and English otherwise.
    /// </summary>
    public static CultureInfo LanguageOf(CultureInfo culture)
    {
        for (var current = culture; !Equals(current, CultureInfo.InvariantCulture); current = current.Parent)
        {
            if (Languages.FirstOrDefault(language => current.Name.Equals(language.Name, StringComparison.OrdinalIgnoreCase)) is { } language)
            {
                return language;
            }
        }
        return English;
    }
}
