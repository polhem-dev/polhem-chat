using Bunit;
using Polhem.Chat.UnitTests;
using Polhem.Markdown;
using static Polhem.Chat.UnitTests.ScriptedChatClient;

namespace Polhem.Chat.Blazor.UnitTests;

/// <summary>The application's own buttons on the code blocks of the replies (polhem-dev/polhem-chat#59).</summary>
public class CodeBlockActionsTests : BunitContext
{
    private const string Fenced = "Here:\n\n```csharp\nvar x = 1;\n```\n";

    public CodeBlockActionsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/Polhem.Chat.Blazor/polhem-chat.js");
    }

    private IRenderedComponent<ChatView> HostDriven(ChatConversation conversation, IReadOnlyList<MarkdownCodeBlockAction>? actions) =>
        Render<ChatView>(parameters => parameters
            .Add(view => view.Conversation, conversation)
            .Add(view => view.CodeBlockActions, actions)
            .Add(view => view.Strings, new ChatStrings()));

    [Fact(DisplayName = "Without actions a reply's code block shows only its copy button")]
    public void NoActions_OnlyCopy()
    {
        var conversation = new ChatConversation();
        conversation.Entries.Add(new AssistantReplyEntry(Fenced));

        var view = HostDriven(conversation, actions: null);

        view.WaitForAssertion(() => Assert.Single(view.FindAll(".pch-reply pre")));
        Assert.Empty(view.FindAll(".pmd-code-action"));
    }

    [Fact(DisplayName = "An action shows on a reply's code block and receives the block's code and language")]
    public void Action_ShowsAndReceivesTheBlock()
    {
        MarkdownCodeBlock? received = null;
        var conversation = new ChatConversation();
        conversation.Entries.Add(new AssistantReplyEntry(Fenced));

        var view = HostDriven(conversation, [new MarkdownCodeBlockAction("Insert", block => received = block)]);

        var button = view.WaitForElement(".pch-reply .pmd-code-action");
        Assert.Equal("Insert", button.TextContent);
        button.Click();
        Assert.NotNull(received);
        Assert.Equal("var x = 1;", received.Code.TrimEnd());
        Assert.Equal("csharp", received.Language);
    }

    [Fact(DisplayName = "A streamed reply shows the actions on its code block only once it is complete")]
    public async Task Streaming_ShowsActionsOnceComplete()
    {
        var pause = new Pause();
        var runner = new ChatRunner(new ScriptedChatClient(Text("```csharp\nvar x"), pause, Text(" = 1;\n```\n")));
        var view = Render<ChatView>(parameters => parameters
            .Add(v => v.Runner, runner)
            .Add(v => v.CodeBlockActions, [new MarkdownCodeBlockAction("Insert", _ => { })])
            .Add(v => v.Strings, new ChatStrings()));

        var sending = view.InvokeAsync(() => runner.SendAsync("Hi"));
        await pause.Reached.Task;
        view.WaitForAssertion(() => Assert.Single(view.FindAll(".pch-reply pre")));
        Assert.Empty(view.FindAll(".pmd-code-action"));

        pause.Release.SetResult();
        await sending;
        view.WaitForAssertion(() => Assert.Single(view.FindAll(".pch-reply .pmd-code-action")));
    }

    [Fact(DisplayName = "Refreshing asks the actions again whether they show, on every reply")]
    public async Task Refresh_AsksIsVisibleAgain()
    {
        var shows = false;
        var conversation = new ChatConversation();
        conversation.Entries.Add(new AssistantReplyEntry(Fenced));
        conversation.Entries.Add(new AssistantReplyEntry(Fenced));
        var view = HostDriven(conversation, [new MarkdownCodeBlockAction("Insert", _ => { }) { IsVisible = _ => shows }]);
        view.WaitForAssertion(() => Assert.Equal(2, view.FindAll(".pch-reply pre").Count));
        Assert.Empty(view.FindAll(".pmd-code-action"));

        shows = true;
        await view.Instance.RefreshCodeBlockActionsAsync();

        view.WaitForAssertion(() => Assert.Equal(2, view.FindAll(".pch-reply .pmd-code-action").Count));
    }

    [Fact(DisplayName = "Setting the actions on a view already shown adds them to its replies, and null takes them away")]
    public void Parameter_ChangesAfterRender()
    {
        var conversation = new ChatConversation();
        conversation.Entries.Add(new AssistantReplyEntry(Fenced));
        var view = HostDriven(conversation, actions: null);
        view.WaitForAssertion(() => Assert.Single(view.FindAll(".pch-reply pre")));

        view.Render(parameters => parameters.Add(v => v.CodeBlockActions, [new MarkdownCodeBlockAction("Insert", _ => { })]));
        view.WaitForAssertion(() => Assert.Single(view.FindAll(".pch-reply .pmd-code-action")));

        view.Render(parameters => parameters.Add(v => v.CodeBlockActions, null));
        view.WaitForAssertion(() => Assert.Empty(view.FindAll(".pch-reply .pmd-code-action")));
    }
}
