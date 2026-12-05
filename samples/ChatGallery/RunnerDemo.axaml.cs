using System.ClientModel;
using System.Globalization;
using Avalonia.Controls;
using Microsoft.Extensions.AI;
using OpenAI;
using Polhem.Chat;
using Polhem.Markdown;

namespace ChatGallery;

/// <summary>
/// The chat view with a <see cref="ChatRunner"/>: the view sends each prompt through the runner, streams the reply and
/// stops it. The runner answers with <see cref="DemoChatClient"/> until another model is chosen.
/// </summary>
public sealed partial class RunnerDemo : UserControl
{
    private const string KeyVariable = "OPENAI_API_KEY";
    private const string InsertIcon =
        "M21 3H3a2 2 0 0 0-2 2v4h2V5h18v14H3v-4H1v4a2 2 0 0 0 2 2h18a2 2 0 0 0 2-2V5a2 2 0 0 0-2-2zM11 16l4-4-4-4v3H1v2h10v3z";

    private readonly GallerySession _session;

    public RunnerDemo()
        : this(new GallerySession())
    {
    }

    public RunnerDemo(GallerySession session)
    {
        _session = session;
        InitializeComponent();
        ModelStatus.Text = session.ModelDescription;
        PromptNote.Text = session.PromptNote;

        // The short way: one line gives the view a runner, which sends, streams and stops.
        Chat.Runner = session.Runner;
        // A button of the application's own on the code blocks of the replies: it puts the block's code in the prompt box.
        Chat.CodeBlockActions =
        [
            new MarkdownCodeBlockAction("Insert into the prompt", block => Chat.Prompt = block.Code.TrimEnd())
            {
                IconPath = InsertIcon,
            },
        ];
        Chat.Suggestions = ["Plan three days in Kyoto", "Give me a long reply", "Show me an error", "Delete my old notes", "規劃京都三日遊", "规划京都三日游", "京都の三日間の旅を計画して"];

        var providerBox = ProviderBox;
        var endpointFields = EndpointFields;
        providerBox.SelectionChanged += (_, _) => endpointFields.IsVisible = providerBox.SelectedIndex == 1;
        UseButton.Click += (_, _) => UseModel(providerBox.SelectedIndex == 1);
    }


    private void UseModel(bool endpoint)
    {
        if (!endpoint)
        {
            Replace(DemoTools.WithTools(new DemoChatClient()), DemoTools.Options, "Scripted replies.", scripted: true);
            return;
        }

        var key = KeyBox.Text;
        if (string.IsNullOrWhiteSpace(key))
        {
            key = Environment.GetEnvironmentVariable(KeyVariable);
        }
        if (string.IsNullOrWhiteSpace(key)
            || !Uri.TryCreate(EndpointBox.Text, UriKind.Absolute, out var uri)
            || ModelBox.Text is not { Length: > 0 } model)
        {
            ModelStatus.Text = "Enter an endpoint, a model and a key, or set " + KeyVariable + ".";
            return;
        }

        // The key stays in memory for this session only; the gallery never stores it.
        var openAi = new OpenAIClient(new ApiKeyCredential(key), new OpenAIClientOptions { Endpoint = uri });
        var client = openAi.GetChatClient(model).AsIChatClient().AsBuilder().UseFunctionInvocation().Build();
        var tool = AIFunctionFactory.Create(
            () => DateTimeOffset.Now.ToString("F", CultureInfo.InvariantCulture),
            ToolTitles.CurrentTimeTool,
            "Returns the current local date and time.");
        Replace(client, new ChatOptions { Tools = [tool, DemoTools.DeleteNotes] }, model + " at " + uri.Host + ".", scripted: false);
    }

    private void Replace(IChatClient client, ChatOptions? options, string description, bool scripted)
    {
        // The runner reads the client when a turn starts, so a turn in progress finishes on the previous one.
        _session.Runner.Client = client;
        _session.Runner.Options = options;
        _session.ModelDescription = description;
        _session.UsesScriptedReplies = scripted;
        ModelStatus.Text = description;
        PromptNote.Text = _session.PromptNote;
    }
}
