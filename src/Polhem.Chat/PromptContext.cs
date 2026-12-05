namespace Polhem.Chat;

/// <summary>
/// Text sent to the model with a prompt that the user did not type, such as the selected text of a document or the file
/// the user is working on. A view shows its <see cref="DisplayLabel"/>, or its <see cref="Label"/> when it has none, on
/// the prompt, like a file, and never its text.
/// </summary>
/// <remarks>
/// <para>
/// A <see cref="ChatRunner.MessageSending"/> handler adds it to <see cref="MessageSendingEventArgs.Context"/>. It is kept
/// with its prompt in the history, so <see cref="ChatRunner.RegenerateAsync"/> and
/// <see cref="ChatRunner.EditLastPromptAsync"/> send it again and <see cref="ChatConversation.LoadHistory"/> shows it
/// again.
/// </para>
/// <para>
/// The model receives it as text before the prompt, in the same message, so it works with providers that take no text
/// attachments. It reads the context under its <see cref="Label"/> only, never its <see cref="DisplayLabel"/>, so the
/// model's instructions can name a fixed label while a view shows one in the user's language.
/// </para>
/// </remarks>
public sealed class PromptContext
{
    private readonly string? _displayLabel;

    /// <summary>Initializes a new instance of the <see cref="PromptContext"/> class.</summary>
    /// <param name="label">The short name a view shows on the prompt, such as "Selection" or a file name.</param>
    /// <param name="text">The text the model receives.</param>
    /// <exception cref="ArgumentException">The label is blank.</exception>
    public PromptContext(string label, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentNullException.ThrowIfNull(text);
        Label = label;
        Text = text;
    }

    /// <summary>
    /// Gets the short name the model receives with the text, which a view also shows on the prompt when
    /// <see cref="DisplayLabel"/> is not set.
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// Gets the short name a view shows on the prompt in place of <see cref="Label"/>, such as a translation of it, or
    /// <see langword="null"/> to show <see cref="Label"/>.
    /// </summary>
    /// <remarks>
    /// The model never receives it. A blank value is kept as <see langword="null"/>. It is kept with the prompt in the
    /// history, so <see cref="ChatConversation.LoadHistory"/> shows it again.
    /// </remarks>
    public string? DisplayLabel
    {
        get => _displayLabel;
        init => _displayLabel = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    /// <summary>Gets the text the model receives.</summary>
    public string Text { get; }
}
