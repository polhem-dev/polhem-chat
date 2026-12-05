using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Polhem.Chat.UnitTests;
using Polhem.Markdown;
using Polhem.Markdown.Avalonia;
using static Polhem.Chat.Avalonia.UnitTests.ViewHost;
using static Polhem.Chat.UnitTests.ScriptedChatClient;

namespace Polhem.Chat.Avalonia.UnitTests;

/// <summary>The application's own buttons on the code blocks of the replies (polhem-dev/polhem-chat#59).</summary>
[Collection(HeadlessCollection.Name)]
public class CodeBlockActionsTests(HeadlessSession session)
{
    private const string Fenced = "Here:\n\n```csharp\nvar x = 1;\n```\n";
    private const string Label = "Insert";

    private static List<Button> ActionButtons(Control root) =>
        [.. Descendants<Button>(root).Where(button => AutomationProperties.GetName(button) == Label)];

    private static ChatView ViewOf(params AssistantReplyEntry[] replies)
    {
        var conversation = new ChatConversation();
        foreach (var reply in replies)
        {
            conversation.Entries.Add(reply);
        }
        return new ChatView { Conversation = conversation };
    }

    [Fact(DisplayName = "Without actions a reply's code block shows no button of the application's")]
    public Task NoActions_NoButtons() => session.RunAsync(() =>
    {
        var view = ViewOf(new AssistantReplyEntry(Fenced));
        Show(view);

        Assert.Null(Assert.Single(Descendants<MarkdownViewer>(EntryView(view, 0))).CodeBlockActions);
        Assert.Empty(ActionButtons(EntryView(view, 0)));
    });

    [Fact(DisplayName = "An action shows on a reply's code block and receives the block's code and language")]
    public Task Action_ShowsAndReceivesTheBlock() => session.RunAsync(() =>
    {
        MarkdownCodeBlock? received = null;
        var view = ViewOf(new AssistantReplyEntry(Fenced));
        view.CodeBlockActions = [new MarkdownCodeBlockAction(Label, block => received = block)];
        var window = Show(view);

        var button = Assert.Single(ActionButtons(EntryView(view, 0)));
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Settle(window);

        Assert.NotNull(received);
        Assert.Equal("var x = 1;", received.Code.TrimEnd());
        Assert.Equal("csharp", received.Language);
    });

    [Fact(DisplayName = "A streamed reply shows the actions on its code block only once it is complete")]
    public Task Streaming_ShowsActionsOnceComplete() => session.RunAsync(async () =>
    {
        var pause = new Pause();
        var runner = new ChatRunner(new ScriptedChatClient(Text("```csharp\nvar x"), pause, Text(" = 1;\n```\n")));
        var view = new ChatView { Runner = runner, CodeBlockActions = [new MarkdownCodeBlockAction(Label, _ => { })] };
        var window = Show(view);

        var sending = runner.SendAsync("Hi");
        await pause.Reached.Task;
        Settle(window);
        var reply = EntryView(view, 1);
        Assert.Null(Assert.Single(Descendants<MarkdownViewer>(reply)).CodeBlockActions);
        Assert.Empty(ActionButtons(reply));

        pause.Release.SetResult();
        await sending;
        Settle(window);

        Assert.Single(ActionButtons(EntryView(view, 1)));
    });

    [Fact(DisplayName = "Refreshing asks the actions again whether they show, on every reply")]
    public Task Refresh_AsksIsVisibleAgain() => session.RunAsync(() =>
    {
        var shows = false;
        var view = ViewOf(new AssistantReplyEntry(Fenced), new AssistantReplyEntry(Fenced));
        view.CodeBlockActions = [new MarkdownCodeBlockAction(Label, _ => { }) { IsVisible = _ => shows }];
        var window = Show(view);
        Assert.Empty(ActionButtons(view));

        shows = true;
        view.RefreshCodeBlockActions();
        Settle(window);

        Assert.Equal(2, ActionButtons(view).Count);
    });

    [Fact(DisplayName = "Setting the actions on a view already shown adds them to its replies, and null takes them away")]
    public Task Property_ChangesAfterShown() => session.RunAsync(() =>
    {
        var view = ViewOf(new AssistantReplyEntry(Fenced));
        var window = Show(view);

        view.CodeBlockActions = [new MarkdownCodeBlockAction(Label, _ => { })];
        Settle(window);
        Assert.Single(ActionButtons(view));

        view.CodeBlockActions = null;
        Settle(window);
        Assert.Empty(ActionButtons(view));
    });
}
