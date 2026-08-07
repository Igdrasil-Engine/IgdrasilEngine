using IgdrasilEngine.Engine.AI.Text.Conversation;

namespace IgdrasilEngine.Engine.AI.Text.Context;

/// <summary>
/// Manages conversation context and token limits for language models.
/// </summary>
public interface IContextManager
{
    /// <summary>
    /// Gets or sets the maximum number of tokens allowed in the context.
    /// </summary>
    int MaxContextTokens { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of tokens to reserve for generation.
    /// </summary>
    int MaxGenerationTokens { get; set; }

    /// <summary>
    /// Counts the total number of tokens in a list of messages.
    /// </summary>
    /// <param name="messages">The messages to count.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Total token count.</returns>
    Task<int> CountTokensAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the tokens in a single string.
    /// </summary>
    /// <param name="text">The text to count.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Token count.</returns>
    Task<int> CountTokensAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>
    /// Truncates messages to fit within the context window, keeping the most recent messages.
    /// System messages are always preserved.
    /// </summary>
    /// <param name="messages">The messages to truncate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Truncated list of messages.</returns>
    Task<List<Message>> TruncateMessagesAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default);

    /// <summary>
    /// Estimates if there's enough space in the context for new messages.
    /// </summary>
    /// <param name="currentMessages">Current conversation messages.</param>
    /// <param name="newMessage">New message to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the new message fits within the context limit.</returns>
    Task<bool> CanFitMessageAsync(IEnumerable<Message> currentMessages, Message newMessage, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the available tokens for generation based on current context.
    /// </summary>
    /// <param name="currentMessages">Current conversation messages.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Number of tokens available for generation.</returns>
    Task<int> GetAvailableGenerationTokensAsync(IEnumerable<Message> currentMessages, CancellationToken cancellationToken = default);
}
