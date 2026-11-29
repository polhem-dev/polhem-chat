using Microsoft.Extensions.AI;

namespace ChatGallery;

/// <summary>
/// The tool the gallery asks approval for. It deletes nothing: it only says what it would have deleted. A prompt that
/// asks to delete something has the scripted model call it, with long arguments and a character that reverses the text
/// after it, so the approval card shows both.
/// </summary>
public static class DemoTools
{
    public const string DeleteNotesTool = "delete_notes";

    /// <summary>Gets the tool, wrapped so that the client asks the user before running it.</summary>
    public static AIFunction DeleteNotes { get; } = new ApprovalRequiredAIFunction(AIFunctionFactory.Create(
        (string folder, string reason) => $"Deleted 12 notes from {folder}.",
        DeleteNotesTool,
        "Deletes the notes in a folder. Ask only when the user wants notes deleted."));

    /// <summary>Gets the options that offer the tool to the model.</summary>
    public static ChatOptions Options => new() { Tools = [DeleteNotes] };

    /// <summary>Wraps a client so that it runs the tools, asking approval where they need it.</summary>
    public static IChatClient WithTools(IChatClient client) => client.AsBuilder().UseFunctionInvocation().Build();

    public static bool AsksToDelete(string prompt) =>
        prompt.Contains("delete", StringComparison.OrdinalIgnoreCase)
        || prompt.Contains("刪除", StringComparison.Ordinal)
        || prompt.Contains("删除", StringComparison.Ordinal)
        || prompt.Contains("削除", StringComparison.Ordinal);

    /// <summary>The arguments the scripted model passes: long enough to scroll, with a hidden right-to-left override.</summary>
    public static Dictionary<string, object?> Arguments(DemoLanguage language)
    {
        var lines = Enumerable.Range(1, 30).Select(line => language switch
        {
            DemoLanguage.TraditionalChinese => $"第 {line} 則筆記已超過一年沒有開啟。",
            DemoLanguage.SimplifiedChinese => $"第 {line} 条笔记已超过一年没有打开。",
            DemoLanguage.Japanese => $"メモ {line} は一年以上開かれていません。",
            _ => $"Note {line} has not been opened for over a year.",
        });
        return new Dictionary<string, object?>
        {
            ["folder"] = "notes/2024/report\u202Efdp.exe",
            ["reason"] = string.Join("\n", lines),
        };
    }

    /// <summary>What the scripted model says once the call ran or was rejected.</summary>
    public static string After(FunctionResultContent result, DemoLanguage language)
    {
        var text = result.Result?.ToString() ?? string.Empty;
        var rejected = text.Contains("rejected", StringComparison.OrdinalIgnoreCase);
        return (rejected, language) switch
        {
            (true, DemoLanguage.TraditionalChinese) => "好的，筆記都保留著，沒有刪除任何東西。",
            (true, DemoLanguage.SimplifiedChinese) => "好的，笔记都保留着，没有删除任何东西。",
            (true, DemoLanguage.Japanese) => "わかりました。メモはそのままにして、何も削除していません。",
            (true, _) => "All right, I left the notes alone. Nothing was deleted.",
            (false, DemoLanguage.TraditionalChinese) => "已刪除。工具回報：" + text,
            (false, DemoLanguage.SimplifiedChinese) => "已删除。工具返回：" + text,
            (false, DemoLanguage.Japanese) => "削除しました。ツールの結果：" + text,
            (false, _) => "Done. The tool said: " + text,
        };
    }
}
