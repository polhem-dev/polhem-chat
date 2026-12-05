using Avalonia;
using Avalonia.Media;
using Avalonia.VisualTree;
using Polhem.Markdown;

namespace Polhem.Chat.Avalonia;

/// <summary>
/// How the default template renders an <see cref="AssistantReplyEntry"/>: the Markdown options its viewer applies, the
/// font its CJK text is drawn in, and the application's buttons on its code blocks.
/// </summary>
public partial class ChatView
{
    /// <summary>Defines the <see cref="MarkdownOptions"/> property.</summary>
    public static readonly StyledProperty<MarkdownOptions?> MarkdownOptionsProperty =
        AvaloniaProperty.Register<ChatView, MarkdownOptions?>(nameof(MarkdownOptions));

    /// <summary>Defines the <see cref="CjkFontFamily"/> property.</summary>
    public static readonly StyledProperty<FontFamily?> CjkFontFamilyProperty =
        AvaloniaProperty.Register<ChatView, FontFamily?>(nameof(CjkFontFamily));

    /// <summary>Defines the <see cref="CodeBlockActions"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<MarkdownCodeBlockAction>?> CodeBlockActionsProperty =
        AvaloniaProperty.Register<ChatView, IReadOnlyList<MarkdownCodeBlockAction>?>(nameof(CodeBlockActions));

    /// <summary>
    /// Gets or sets the options the replies are rendered with. <see langword="null"/>, the default, loads no images.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A reply comes from the model, so its text is not trusted: a prompt injection can have the model write an image
    /// whose address carries data from the conversation, and loading the image sends that data to the image's server.
    /// By default the reply template therefore shows a reply's images as their alternative text, whether written in
    /// Markdown or as an HTML <c>img</c>. Links and the other options keep the defaults of
    /// <see cref="Polhem.Markdown.MarkdownOptions"/>.
    /// </para>
    /// <para>
    /// Assigning an instance hands that choice to the application, and a new
    /// <see cref="Polhem.Markdown.MarkdownOptions"/> loads images over <c>https</c> from any host.
    /// <see cref="Polhem.Markdown.MarkdownOptions.AllowedImageHosts"/> narrows that to listed hosts; list only hosts the
    /// application controls, since a host whose requests others can read gives no protection. Assign a new instance to
    /// change the options; changing the sets of the assigned one does not rebuild the replies already shown.
    /// </para>
    /// <para>
    /// Only the package's own reply template applies this property. A template the application registers for
    /// <see cref="AssistantReplyEntry"/> shows replies with its own viewer, whose options are the application's to set:
    /// a <see cref="Polhem.Markdown.Avalonia.MarkdownViewer"/> without options loads images over <c>https</c>.
    /// </para>
    /// </remarks>
    public MarkdownOptions? MarkdownOptions
    {
        get => GetValue(MarkdownOptionsProperty);
        set => SetValue(MarkdownOptionsProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family the replies draw CJK text in, such as
    /// <c>PingFang TC, Microsoft JhengHei UI, Noto Sans CJK TC</c>. <see langword="null"/>, the default, leaves it to
    /// the fallback fonts, which can draw bold CJK text regular.
    /// </summary>
    /// <remarks>
    /// The view does not choose a family itself, because Traditional Chinese, Simplified Chinese and Japanese draw the
    /// same characters differently.
    /// </remarks>
    public FontFamily? CjkFontFamily
    {
        get => GetValue(CjkFontFamilyProperty);
        set => SetValue(CjkFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the application's own buttons on the code blocks of the replies, such as "Insert at cursor", shown in
    /// this order before the copy button, or <see langword="null"/>, the default, for none.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The view passes the list to the viewer of every reply, as <see cref="Polhem.Markdown.Avalonia.MarkdownViewer.CodeBlockActions"/>.
    /// An action receives the block's code and language, not the reply it is in.
    /// </para>
    /// <para>
    /// A reply shows the buttons once it has stopped streaming: until then its last block may still be growing, and an
    /// action would act on code the model has not finished writing. The copy button of a block shows as before.
    /// </para>
    /// <para>
    /// Each action's <see cref="MarkdownCodeBlockAction.IsVisible"/> is asked when a block is built. Call
    /// <see cref="RefreshCodeBlockActions"/> when what it depends on changes, such as whether an editor has the focus.
    /// </para>
    /// <para>
    /// Only the package's own reply template applies this property. A template the application registers for
    /// <see cref="AssistantReplyEntry"/> sets the actions of its own viewer.
    /// </para>
    /// </remarks>
    public IReadOnlyList<MarkdownCodeBlockAction>? CodeBlockActions
    {
        get => GetValue(CodeBlockActionsProperty);
        set => SetValue(CodeBlockActionsProperty, value);
    }

    /// <summary>
    /// Asks each of <see cref="CodeBlockActions"/> again whether it shows on the code blocks of every reply, for when what
    /// its <see cref="MarkdownCodeBlockAction.IsVisible"/> depends on has changed, such as whether an editor has the focus.
    /// </summary>
    public void RefreshCodeBlockActions()
    {
        foreach (var viewer in this.GetVisualDescendants().OfType<ReplyMarkdownViewer>())
        {
            if (viewer.IsShownBy(this))
            {
                viewer.RefreshCodeBlockActions();
            }
        }
    }
}
