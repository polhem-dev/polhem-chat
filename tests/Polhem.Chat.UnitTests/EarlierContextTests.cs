using System.Text.Json;
using Microsoft.Extensions.AI;
using static Polhem.Chat.UnitTests.ScriptedChatClient;

namespace Polhem.Chat.UnitTests;

/// <summary>
/// <see cref="ChatRunner.SupersedesEarlierContext"/>: which prompts send their context in full, which send it by its
/// label alone, and what the history keeps.
/// </summary>
public class EarlierContextTests
{
    private const string Note = "Sent with this earlier prompt and not repeated; a later prompt carries the current text.";

    private static string Full(string label, string text) => $"<context label=\"{label}\">\n{text}\n</context>\n\n";

    private static string ByLabel(string label) => $"<context label=\"{label}\">\n{Note}\n</context>\n\n";

    /// <summary>Sends each prompt with the context given for it, in order.</summary>
    private static async Task SendAllAsync(ChatRunner runner, params (string Text, PromptContext[] Context)[] prompts)
    {
        var next = 0;
        runner.MessageSending += (_, e) =>
        {
            foreach (var context in prompts[next].Context)
            {
                e.Context.Add(context);
            }
        };
        for (; next < prompts.Length; next++)
        {
            await runner.SendAsync(prompts[next].Text);
        }
    }

    [Fact(DisplayName = "Earlier prompts send the document by its label, and the latest one that carries it sends it in full")]
    public async Task Send_OptionSet_EarlierContextGoesByLabel()
    {
        var client = new ScriptedChatClient(Text("Answer"));
        var runner = new ChatRunner(client) { SupersedesEarlierContext = context => context.Label == "Document" };

        await SendAllAsync(
            runner,
            ("Summarize it", [new PromptContext("Document", "Draft one.")]),
            ("Shorten it", [new PromptContext("Document", "Draft two.")]),
            ("And the title?", []));

        Assert.Equal(
            [ByLabel("Document") + "Summarize it", "Answer", Full("Document", "Draft two.") + "Shorten it", "Answer", "And the title?"],
            client.Requests[^1].Select(message => message.Text));
        Assert.Equal(
            [ByLabel("Document") + "Summarize it", "Answer", Full("Document", "Draft two.") + "Shorten it"],
            client.Requests[1].Select(message => message.Text));
    }

    [Fact(DisplayName = "Every context before the chosen prompt goes by its label, and every context after it is sent in full")]
    public async Task Send_OptionSet_OtherContextFollowsThePromptItBelongsTo()
    {
        var client = new ScriptedChatClient(Text("Answer"));
        var runner = new ChatRunner(client) { SupersedesEarlierContext = context => context.Label == "Document" };

        await SendAllAsync(
            runner,
            ("Fix this", [new PromptContext("Selection", "teh"), new PromptContext("Document", "Draft one.")]),
            ("Summarize it", [new PromptContext("Document", "Draft two.")]),
            ("And this?", [new PromptContext("Selection", "recieve")]));

        Assert.Equal(
            [
                ByLabel("Selection") + ByLabel("Document") + "Fix this",
                "Answer",
                Full("Document", "Draft two.") + "Summarize it",
                "Answer",
                Full("Selection", "recieve") + "And this?",
            ],
            client.Requests[^1].Select(message => message.Text));
    }

    [Fact(DisplayName = "When no prompt carries a context the function accepts, every context is sent in full")]
    public async Task Send_NothingAccepted_SendsEveryContextInFull()
    {
        var client = new ScriptedChatClient(Text("Answer"));
        var runner = new ChatRunner(client) { SupersedesEarlierContext = context => context.Label == "Document" };

        await SendAllAsync(
            runner,
            ("Fix this", [new PromptContext("Selection", "teh")]),
            ("And this?", [new PromptContext("Selection", "recieve")]));

        Assert.Equal(
            [Full("Selection", "teh") + "Fix this", "Answer", Full("Selection", "recieve") + "And this?"],
            client.Requests[^1].Select(message => message.Text));
    }

    [Fact(DisplayName = "Without the option, every prompt sends its context in full, as before")]
    public async Task Send_OptionNotSet_SendsEveryContextInFull()
    {
        var client = new ScriptedChatClient(Text("Answer"));
        var runner = new ChatRunner(client);

        await SendAllAsync(
            runner,
            ("Summarize it", [new PromptContext("Document", "Draft one.")]),
            ("Shorten it", [new PromptContext("Document", "Draft two.")]));

        Assert.Equal(
            [Full("Document", "Draft one.") + "Summarize it", "Answer", Full("Document", "Draft two.") + "Shorten it"],
            client.Requests[^1].Select(message => message.Text));
    }

    [Fact(DisplayName = "A prompt sent by its label keeps its files after the text")]
    public async Task Send_OptionSet_EarlierPromptKeepsItsFiles()
    {
        var client = new ScriptedChatClient(Text("Answer"));
        var runner = new ChatRunner(client) { SupersedesEarlierContext = _ => true };
        var picture = new ChatAttachmentLimits().Check("photo.png", AttachmentTests.Png, []).Attachment!;
        var first = true;
        runner.MessageSending += (_, e) =>
        {
            e.Context.Add(new PromptContext("Document", first ? "Draft one." : "Draft two."));
            first = false;
        };

        await runner.SendAsync("Describe it", [picture], CancellationToken.None);
        await runner.SendAsync("Again");

        Assert.Collection(
            client.Requests[^1][0].Contents,
            content => Assert.Equal(ByLabel("Document") + "Describe it", Assert.IsType<TextContent>(content).Text),
            content => Assert.Same(picture, content));
    }

    [Fact(DisplayName = "The history and the entries keep every context's text, and a saved history keeps every copy")]
    public async Task SaveHistory_OptionSet_KeepsEveryContextInFull()
    {
        var client = new ScriptedChatClient(Text("Answer"));
        var runner = new ChatRunner(client) { SupersedesEarlierContext = context => context.Label == "Document" };
        await SendAllAsync(
            runner,
            ("Summarize it", [new PromptContext("Document", "Draft one.")]),
            ("Shorten it", [new PromptContext("Document", "Draft two.")]));

        Assert.Equal(
            ["Draft one.", "Draft two."],
            runner.Conversation.Entries.OfType<UserPromptEntry>().Select(entry => entry.Context.Single().Text));

        var json = JsonSerializer.Serialize(runner.Conversation.SaveHistory(), AIJsonUtilities.DefaultOptions);
        var loaded = new ChatConversation();
        loaded.LoadHistory(JsonSerializer.Deserialize<List<ChatMessage>>(json, AIJsonUtilities.DefaultOptions)!);

        Assert.Equal(
            ["Draft one.", "Draft two."],
            loaded.Entries.OfType<UserPromptEntry>().Select(entry => entry.Context.Single().Text));
        Assert.Equal(
            [Full("Document", "Draft one.") + "Summarize it", "Answer", Full("Document", "Draft two.") + "Shorten it", "Answer"],
            loaded.CreateRequestMessages().Select(message => message.Text));
    }
}
