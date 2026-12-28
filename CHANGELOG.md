# Changelog

**English** | [繁體中文](CHANGELOG.zh-TW.md)

Notable changes to the Polhem.Chat packages, a few lines per version. Each version links to its release notes under
[`docs/en/changelogs/`](docs/en/changelogs/), which describe every change in full and, for each change in behaviour,
who it affects and what to do. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and
versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

- **Change:** both views take `Polhem.Markdown.Avalonia` and `Polhem.Markdown.Blazor` 0.15.0, and with them
  `Polhem.Markdown` 0.15.0; it was 0.9.0. Both viewers pin `Polhem.Markdown` to exactly 0.15.0, so an application that
  references it itself uses 0.15.0, and one that references a viewer package itself uses 0.15.0 or later. What the
  viewers gained is in the [Polhem.Markdown changelog](https://github.com/polhem-dev/polhem-markdown/blob/main/CHANGELOG.md).

## [0.9.1] - 2026-12-11

Details: [docs/en/changelogs/0.9.1.md](docs/en/changelogs/0.9.1.md)

- `Polhem.Chat.Blazor` needs `Microsoft.AspNetCore.Components.Web` 10.0.16 or later; it used to accept 10.0.1. From
  10.0.16 it no longer brings in a package with the ASP.NET Core denial of service vulnerability GHSA-rqwp-67g9-2w53,
  which reached the component through `Microsoft.Extensions.Validation`. A server app takes these components from the
  ASP.NET Core shared framework instead, so it needs the 10.0.16 runtime.

## [0.9.0] - 2026-12-07

Details: [docs/en/changelogs/0.9.0.md](docs/en/changelogs/0.9.0.md)

- `AttachmentConversionChatClient` sends each attachment of a user message as the model takes it: as it is when
  `ChatAttachmentConversionOptions.Accepts` takes its type, converted by an `IChatAttachmentConverter` otherwise, such
  as the built-in `ChatTextFileConverter` (text files as text). It converts when a request is sent and keeps the
  original files in the conversation. `CanAttach` tells which types to allow; an attachment no converter takes fails with
  `ChatAttachmentNotSupportedException` or is left out. Nothing changes for an application that does not add it.

- Both views take `CodeBlockActions`, buttons of the application's own on the code blocks of the replies, such as "Insert at cursor" (polhem-dev/polhem-chat#59). They are Polhem.Markdown's `MarkdownCodeBlockAction`, show once a reply has stopped streaming, and are asked again whether they show with `RefreshCodeBlockActions()` in the Avalonia view and `RefreshCodeBlockActionsAsync()` in the Blazor view. With none set, the copy button stays the only one.
- `PromptContext.DisplayLabel` sets the label the views show on the prompt, apart from the `Label` the model receives (polhem-dev/polhem-chat#64). The model's instructions can then name a fixed label while the user sees one in their own language. `SaveHistory` and `LoadHistory` keep both; nothing changes for an application that sets none.

## [0.8.0] - 2026-12-02

Details and migration steps: [docs/en/changelogs/0.8.0.md](docs/en/changelogs/0.8.0.md)

- **Change:** both views take `Polhem.Markdown.Avalonia` and `Polhem.Markdown.Blazor` 0.9.0, and with them `Polhem.Markdown` 0.9.0. Both viewers pin `Polhem.Markdown` to exactly 0.9.0, so an application that references it itself uses 0.9.0, and one that references a viewer package itself uses 0.9.0 or later.
- **Change:** Mermaid diagrams in replies are drawn by [Mermaider](https://github.com/nullean/mermaider), a new dependency of `Polhem.Markdown`: more diagram types are drawn, and a diagram with a statement Mermaider does not read shows as code. In the Blazor view the `.pmd-d-*` classes are gone and `--pmd-diagram-bg` sets the diagram background.
- Text copied from a reply in the Blazor view is the text the Avalonia view copies: an image is its alternative text and an inline formula its LaTeX.

## [0.7.0] - 2026-12-02

Details and migration steps: [docs/en/changelogs/0.7.0.md](docs/en/changelogs/0.7.0.md)

- `ChatRunner.SupersedesEarlierContext` sends earlier prompts' context by its label alone: the latest prompt that carries a `PromptContext` the function accepts, and every prompt after it, send their context in full, and each earlier context goes to the model as its label with a note that it is not repeated. An application that sends the same document with each prompt no longer sends a copy of it for every earlier prompt. `SaveHistory` and the views keep every context's text; nothing changes for an application that does not set it.
- A table wider than a reply shows a button at its top right corner that opens the whole table over the window (Avalonia) or the page (Blazor), where it scrolls both ways. `ChatStrings.ExpandTable` labels the button, in every language the package ships.
- **Change:** both views take `Polhem.Markdown.Avalonia` and `Polhem.Markdown.Blazor` 0.8.0, and with them `Polhem.Markdown` 0.8.0 and the viewer fixes since 0.6.1: the Avalonia viewer no longer reads a `file` image that names a Windows network share, and an unchecked task box stands out from the background. Both viewers pin `Polhem.Markdown` to exactly 0.8.0, so an application that references it itself uses 0.8.0, and one that references a viewer package itself uses 0.8.0 or later. In the Blazor view, a reply's table cells now keep their text on one line, so a wide table scrolls sideways instead of breaking its words.

## [0.6.0] - 2026-11-30

Details and migration steps: [docs/en/changelogs/0.6.0.md](docs/en/changelogs/0.6.0.md)

- Replies can load images from listed hosts only: `MarkdownOptions.AllowedImageHosts`, from Polhem.Markdown 0.6.1, works on both views' `MarkdownOptions`, so an application can show the images of its own hosts without allowing every `https` host. The guides show how.
- **Change:** both views take `Polhem.Markdown.Avalonia` and `Polhem.Markdown.Blazor` 0.6.1, and with them `Polhem.Markdown` 0.6.1. Both viewers pin `Polhem.Markdown` to exactly 0.6.1, so an application that references it itself uses 0.6.1, and one that references a viewer package itself uses 0.6.1 or later.

## [0.5.0] - 2026-11-29

Details and migration steps: [docs/en/changelogs/0.5.0.md](docs/en/changelogs/0.5.0.md)

- `ChatStrings` ships Simplified Chinese and Japanese: `ChatStrings.ForCulture` returns Simplified Chinese for the `zh-Hans` cultures (`zh-CN`, `zh-SG`) and Japanese for the `ja` cultures, and both views show them when they are created in one of those cultures. Those cultures got the English texts before.

## [0.4.0] - 2026-11-28

Details and migration steps: [docs/en/changelogs/0.4.0.md](docs/en/changelogs/0.4.0.md)

- Both views take `Commands`, prompts the host offers in the prompt box: typing `/` at the start of the box lists the `PromptCommand` items whose name matches, the arrow keys and Enter choose one with the keyboard alone, and a screen reader announces the selected one. A command fills the box for the user to finish, or sends at once with `SendsImmediately`. The host can change the list at any time; nothing changes for a host that provides none.
- `PromptContext` sends text with a prompt that the user did not type, such as the selected text of a document: a `MessageSending` handler adds it to `MessageSendingEventArgs.Context`. The model receives it before the prompt in the same text block, and both views show only its label on the prompt, like a file. `SaveHistory` and `LoadHistory` keep it, and regenerating or editing the last prompt sends it again. Nothing changes for an application that adds none.
- **Changed:** The views take `Polhem.Markdown.Avalonia` and `Polhem.Markdown.Blazor` 0.5.0, and so `Polhem.Markdown` 0.5.0. An application that references one of them itself takes 0.5.0 too.

## [0.3.0] - 2026-11-27

Details and migration steps: [docs/en/changelogs/0.3.0.md](docs/en/changelogs/0.3.0.md)

- **New package:** `Polhem.Chat.Blazor`, the chat component for Blazor (Interactive Server and WebAssembly): the conversation with streamed Markdown, the activity line, tool approval, the prompt box with attachments, regenerate and edit, slots, entry templates and theme variables. The `ChatGallery.Blazor` sample shows both modes.
- `ChatComposer` in `Polhem.Chat` holds what the user does with a chat view apart from drawing it (the prompt box, files, submitting, stopping, regenerating, editing, approving), for views on any UI framework; `ChatView` uses it, and its tests pass unchanged.
- `ChatPicturePreview` in `Polhem.Chat` tells whether an attached picture is small enough to preview, from its header and without decoding it; the views use it before they show a picture.
- `ChatStrings.ShowActivity` names the toggle that shows the reasoning and the tool calls; the Avalonia view's toggle now has it as its tooltip and accessible name.
- While a reply streams, both views show the syntax its last block leaves open as it will look once complete: emphasis and code spans closed, a link as its text until its address ends, a table's header row as a table.
- **Security:** Bidirectional embeddings, overrides and isolates in a reply or the reasoning, written as characters or as references such as `&#x202E;`, show as escapes (`\u{202E}`) in both views, so a reply reads as what it holds; right-to-left text shows as before. `VisibleText.EscapeBidiControls` does it for a reply template of the application's own.
- **Security:** A GIF whose frames reach past its declared size, or a picture of more than 5 MB, no longer gets a preview.
- **Changed:** `PromptSubmittedEventArgs` and `ChatAttachmentRejectedEventArgs` moved to `Polhem.Chat`.
- **Changed:** `ChatViewStrings` is now `ChatStrings` in `Polhem.Chat`, shared by the views of every UI framework, with `DescribeTurn` and `DescribeToolStatus`; `VisibleText` is public there.
- **Changed:** The prompt box, its attached files and its attach, send and stop buttons sit in one rounded card in the conversation, with no line above it; send and stop are icons, with their text as the tooltip and accessible name.
- **Changed:** The views take `Polhem.Markdown.Avalonia` and `Polhem.Markdown.Blazor` 0.4.1, and so `Polhem.Markdown` 0.4.1. An application that references one of them itself takes 0.4.1 too.
- **Fixed:** On Android, the activity icon drew as a black square while a reply was in progress; it now plays.
- **Fixed:** The Avalonia `ChatView` ignored `BorderBrush`, `BorderThickness` and `CornerRadius`; they now draw a frame around the view and round its corners. It still has none by default.

## [0.2.1] - 2026-11-25

Details: [docs/en/changelogs/0.2.1.md](docs/en/changelogs/0.2.1.md)

- The view's jump-to-latest button is a round icon: an arrow down, or three pulsing dots while a reply is in progress. Its text stays as the tooltip and the accessible name, and the dots take the new `PolhemChatScrollButtonDotBrush` resource.

## [0.2.0] - 2026-11-25

Details and migration steps: [docs/en/changelogs/0.2.0.md](docs/en/changelogs/0.2.0.md)

- **Security:** A tool wrapped in `ApprovalRequiredAIFunction` runs only after the user approves it on its card, which shows the arguments in full with hidden characters escaped; stopping or ending the turn rejects it.
- **Security:** Files attached to a prompt (`ChatView.AllowsAttachments`, off by default) are checked against `ChatAttachmentLimits`: an allowlist of types read from the content, not the name, and limits on size and count checked before a file is read.
- **Changed:** `ToolCallStatus` has two new values, `AwaitingApproval` and `Rejected`.
- **Changed:** A loaded history shows the files of its user messages, and a user message with files but no text shows as a prompt.
- The last reply can be regenerated and the last prompt edited: `ChatRunner.RegenerateAsync`, `ChatRunner.EditLastPromptAsync`, `ChatConversation.RewindLastPrompt`, and buttons in the view, on by default with a runner (`ChatView.AllowsRewind`).
- `ToolCallTemplate` draws the calls of one tool with a template of the application's own, shown even while the activity is hidden; `ToolCallEntry.TryGetArgument` and `TryGetResult` read their values without reflection.
- `ChatView.HeaderContent`, `PromptHeaderContent` and `PromptFooterContent`, each with a template, show the application's own content above the conversation and above and below the prompt box.
- `ChatTurn.AddEntry` adds an entry of the application's own while a turn is in progress, before the turn's summary.

## [0.1.2] - 2026-11-25

Details and migration steps: [docs/en/changelogs/0.1.2.md](docs/en/changelogs/0.1.2.md)

- **Changed:** `Polhem.Markdown.Avalonia` 0.2.1: replies render highlighted code, math, Mermaid diagrams, footnotes, alerts and allowed raw HTML. It brings `Svg.Skia` and `Avalonia.AvaloniaEdit` as new dependencies.
- **Security:** Replies load no images, written in Markdown or in HTML, so a prompt injection cannot send data out through an image address. `ChatView.MarkdownOptions` allows them.
- `ChatView.CjkFontFamily` draws bold CJK text in replies bold.

## [0.1.1] - 2026-11-24

Details and migration steps: [docs/en/changelogs/0.1.1.md](docs/en/changelogs/0.1.1.md)

- **Changed:** Reasoning and tool calls no longer show as entries; one live activity line tells what the model is doing, and `ChatView.ShowsActivity` brings the entries back.
- **Changed:** A reply's copy button is a small icon that shows while the pointer is over the reply.
- The activity line shows an animated icon, what the model is doing, the running time, the request it is on and the output tokens so far.
- Each turn's summary names its requests when there were several, and the cached part of the input tokens.
- `ChatTurn.BeginCall` lets an application that runs its own loop count its requests; `ChatRunner` counts them itself.
- `ChatView` keeps following the newest entry when a control higher up scrolls itself into view, and when the view grows taller as entries arrive.

## [0.1.0] - 2026-11-24

Details: [docs/en/changelogs/0.1.0.md](docs/en/changelogs/0.1.0.md)

- First release of `Polhem.Chat` and `Polhem.Chat.Avalonia`.
- `ChatConversation`, `ChatTurn` and `ChatRunner` turn the streamed updates of any `IChatClient` into entries a user interface shows.
- `ChatView` shows a conversation run by a `ChatRunner`, or by an application that runs its own loop.
- Replies render as Markdown, and applications add templates for entry types of their own.
- The prompt box sends on Enter and ignores the Enter that confirms an input method's composition.
- English and Traditional Chinese texts, and a theme for Fluent and Semi, light and dark.

[Unreleased]: https://github.com/polhem-dev/polhem-chat/compare/v0.9.1...HEAD
[0.9.1]: https://github.com/polhem-dev/polhem-chat/compare/v0.9.0...v0.9.1
[0.9.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.8.0...v0.9.0
[0.8.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.7.0...v0.8.0
[0.7.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.6.0...v0.7.0
[0.6.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.4.0...v0.5.0
[0.4.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.2.1...v0.3.0
[0.2.1]: https://github.com/polhem-dev/polhem-chat/compare/v0.2.0...v0.2.1
[0.2.0]: https://github.com/polhem-dev/polhem-chat/compare/v0.1.2...v0.2.0
[0.1.2]: https://github.com/polhem-dev/polhem-chat/compare/v0.1.1...v0.1.2
[0.1.1]: https://github.com/polhem-dev/polhem-chat/compare/v0.1.0...v0.1.1
[0.1.0]: https://github.com/polhem-dev/polhem-chat/releases/tag/v0.1.0
