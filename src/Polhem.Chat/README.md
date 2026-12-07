# Polhem.Chat

The conversation model behind the Polhem.Chat controls, on top of any
[Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai) `IChatClient`. It turns streamed
updates into observable entries (text, reasoning, tool calls, usage, errors) and runs each turn with stop, timing and
token counts. It has no UI: add the control for your UI framework, which brings this package with it.

| Package | For |
|---------|-----|
| [Polhem.Chat.Avalonia](https://www.nuget.org/packages/Polhem.Chat.Avalonia) | The chat control for Avalonia |
| [Polhem.Chat.Blazor](https://www.nuget.org/packages/Polhem.Chat.Blazor) | The chat component for Blazor |

![One turn in the ChatGallery sample, drawn by Polhem.Chat.Avalonia: the model calls a weather tool, streams a Markdown reply and shows the time and tokens it used](https://raw.githubusercontent.com/polhem-dev/polhem-chat/main/docs/images/chat-demo.gif)

## Example

A `ChatRunner` sends a turn, streams it into its `Conversation` and stops it. A view shows the conversation, but the
model works without one:

```csharp
var runner = new ChatRunner(chatClient);   // any IChatClient
await runner.SendAsync("Plan three days in Kyoto");

foreach (var entry in runner.Conversation.Entries)
{
    Console.WriteLine(entry.GetType().Name);   // UserPromptEntry, ToolCallEntry, AssistantReplyEntry…
}
```

To send text the user did not type with a prompt, such as the selected text of a document, add a `PromptContext` in
`MessageSending`. The model receives it before the prompt; a view shows only its label:

```csharp
runner.MessageSending += (_, e) =>
{
    if (!e.ReplacesLastPrompt)   // regenerating and editing send the last prompt's context again
    {
        e.Context.Add(new PromptContext("Selection", editor.SelectedText));
    }
};
```

The model receives the context under its label, so its instructions can name it. To show the user a label in their own
language instead, set `DisplayLabel`; the views show it on the prompt, and the model still receives `Label`:

```csharp
e.Context.Add(new PromptContext("Document", editor.Text) { DisplayLabel = Resources.DocumentLabel });
```

The model receives the whole history with every request, so a document sent with each prompt is sent again for every
earlier prompt. `SupersedesEarlierContext` sends it once: the latest prompt that carries a context it accepts, and every
prompt after it, send their context in full, and earlier prompts send theirs by its label alone:

```csharp
runner.SupersedesEarlierContext = context => context.Label is "Document" or "Selection";
```

`Conversation.SaveHistory()` and `LoadHistory(...)` take the history as `Microsoft.Extensions.AI` messages, which the
application stores however it likes; each prompt's context is kept with it, display label included.

### Attachments a model does not take

Models differ in the files they read: one takes PDF, another only pictures, a local model perhaps neither.
`AttachmentConversionChatClient` sends each attachment of a user message as the model takes it: as it is when the model
takes its type, converted otherwise. The converters can be the same for every model; only `Accepts` differs:

```csharp
var conversion = new ChatAttachmentConversionOptions
{
    Accepts = type => type.StartsWith("image/"),   // what this model reads as it is
};
conversion.Converters.Add(new ChatTextFileConverter());   // text files as text
conversion.Converters.Add(myPdfConverter);                // any IChatAttachmentConverter, such as PDF to Markdown

IChatClient client = chatClient.AsBuilder()
    .Use(inner => new AttachmentConversionChatClient(inner, conversion))
    .Build();
```

It converts when a request is sent, so the conversation keeps the original files, and a model that reads PDF still
receives the PDF. An attachment no converter takes fails the request with `ChatAttachmentNotSupportedException`, or is
left out with `UnconvertibleAttachments = UnconvertibleAttachmentHandling.Omit`. `CanAttach(mediaType)` tells which
types to allow in `ChatAttachmentLimits`. Converted text comes from a file from outside, and a model may follow
instructions written in it, as it may in the file itself.

## Learn more

- [Repository](https://github.com/polhem-dev/polhem-chat): getting started, samples and guides for each control.
- [Changelog](https://github.com/polhem-dev/polhem-chat/blob/main/CHANGELOG.md). The package is at 0.x: a minor version
  may still change the API.
