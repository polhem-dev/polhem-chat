# Polhem.Chat.Avalonia guide

**English** | [繁體中文](../zh-TW/avalonia.md)

The full guide to the Avalonia chat control. The [package README](../../src/Polhem.Chat.Avalonia/README.md)
has the short version, and the [ChatGallery](../../samples/ChatGallery) sample shows it running.

## Getting started

The control needs Avalonia 12 or later. Add the theme after your base theme (Fluent, Semi or another):

```xml
<Application.Styles>
  <FluentTheme />
  <chat:ChatTheme />
</Application.Styles>
```

with `xmlns:chat="using:Polhem.Chat.Avalonia"`. Then put a `ChatView` in a window and give it a runner for your client:

```xml
<chat:ChatView x:Name="Chat" />
```

```csharp
Chat.Runner = new ChatRunner(chatClient);
```

Enter sends, Shift+Enter starts a new line, and Esc or the stop button stops the reply.

## Running your own loop

An application with its own tool loop sets `Conversation` instead of `Runner`, handles `PromptSubmitted` and
`StopRequested`, and sets `IsGenerating` while it streams into the conversation with `ChatConversation.BeginTurn`.
Calling `ChatTurn.BeginCall` before each request to the model lets the progress line and the turn summary show how
many requests the turn took.

## Commands in the prompt box

`Commands` takes prompts the user reaches by typing `/` at the start of the prompt box: a list of those whose name
matches what follows opens above the box. The arrow keys move in it, Enter or a click chooses a command and Esc closes
it; while an input method composes, those keys stay with it. A command puts its text in the box for the user to finish,
or, with `SendsImmediately`, sends it at once with the files attached to the box.

```csharp
Chat.Commands = new ObservableCollection<PromptCommand>
{
    new("shorter", "Make this shorter:") { Description = "Cut the text down" },
    new("translate", "Translate the selection to English.") { SendsImmediately = true },
};
```

The view follows an observable collection as the application changes it. Without commands, a slash is plain text.

## The activity line

While a reply is in progress, one line under the conversation shows an animated icon, what the model is doing, the
running time, the request it is on and the output tokens so far. The reasoning and the tool calls do not show as
entries unless `ShowsActivity` is set, or the user opens them with the › at the end of the line. `ActivityIcon` takes
an `avares://` URI of another animated GIF.

## Images and CJK text in replies

A reply is the model's text, so it is not trusted. A prompt injection can have the model write an image whose address
carries data from the conversation, and loading the image would send that data to the image's server. Replies
therefore show no images: each shows its alternative text, written in Markdown or as an HTML `img`.

This holds for the package's reply template. A template of your own for `AssistantReplyEntry` uses its own
`MarkdownViewer`, which loads `https` images unless you give it options. Set them as a value, not through a binding to
the view, because the viewer renders as soon as its text arrives, before such a binding resolves.

To show images, set `MarkdownOptions` to options of your own. A new `MarkdownOptions` allows images over `https` from
any host, which lets the address of an injected image reach any server again. List the hosts you control in
`AllowedImageHosts`, and an image from any other host shows its alternative text. Change the sets before assigning the
options, and assign a new instance to change them later:

```csharp
var options = new MarkdownOptions();                  // Polhem.Markdown
options.AllowedImageHosts.Add("docs.example.com");    // images from your own hosts only
Chat.MarkdownOptions = options;
```

List only hosts you control, with no open redirect: a host whose requests others can read gives no protection.
Polhem.Markdown's documentation of `AllowedImageHosts` gives the matching rules, for subdomains and ports among them.

The same options decide which links can be clicked and how relative links resolve.

Bold Chinese or Japanese text can draw regular through the fallback fonts. Set `CjkFontFamily` to the family for the
language your users read, for example `PingFang TC, Microsoft JhengHei UI, Noto Sans CJK TC` for Traditional Chinese.

## Buttons on code blocks

Set `CodeBlockActions` to put buttons of your own on the code blocks of the replies, before each block's copy button,
such as "Insert at cursor" in an editor. Each is a `MarkdownCodeBlockAction` of Polhem.Markdown, which receives the
block's code and its language. `IsVisible` chooses the blocks that show it; call `RefreshCodeBlockActions()` when what
it depends on changes, such as whether the editor has the focus:

```csharp
Chat.CodeBlockActions =
[
    new MarkdownCodeBlockAction("Insert at cursor", block => editor.InsertAtCaret(block.Code))
    {
        IsVisible = _ => editor.IsFocused,
    },
];
editor.GotFocus += (_, _) => Chat.RefreshCodeBlockActions();
```

A reply shows the buttons once it has stopped streaming, so an action never receives a block the model is still writing.
They apply to the package's reply template; a template of your own for `AssistantReplyEntry` sets them on its own viewer.

## Templates, texts and colors

- Each entry type has a default template. Add a `DataTemplate` to the view's `DataTemplates`, or to any ancestor's, to
  show an entry type of your own or to replace a default. A template of your own for `AssistantReplyEntry` binds its
  viewer's `IsStreaming` to the entry's, as the default does: while the reply streams, the syntax its last block leaves
  open shows as it will once the reply is complete.
- The texts ship in English, Traditional Chinese, Simplified Chinese and Japanese. Assign
  `ChatStrings.ForCulture(culture)`, changed as you like, to `Strings`.
- The colors are brushes in the theme's resources (see `ChatTheme`); declare the same key in your resources to change
  one.
- The view draws no frame by default. Set `BorderBrush`, `BorderThickness` and `CornerRadius` on it to draw one; the
  content is clipped to the rounded corners.
