using IgdrasilEngine.Engine.AI.Neural.Text;
using IgdrasilEngine.Engine.AI.Text.Conversation;

namespace IgdrasilEngine.Engine.AI.Text.Context;

/// <summary>
/// Strategy for managing conversation context when token limits are exceeded.
/// </summary>
public enum ContextStrategy
{
    /// <summary>
    /// Keep most recent messages, drop oldest (except system messages).
    /// </summary>
    KeepRecent,

    /// <summary>
    /// Summarize older messages into a single context message.
    /// </summary>
    Summarize,

    /// <summary>
    /// Use a sliding window, always keeping first N and last M messages.
    /// </summary>
    SlidingWindow,

    /// <summary>
    /// Drop messages based on importance/relevance scores.
    /// </summary>
    ImportanceBased
}

/// <summary>
/// Context management strategy with custom behavior.
/// </summary>
public interface IContextStrategy
{
    /// <summary>
    /// Applies the strategy to reduce message list to fit within token limit.
    /// </summary>
    /// <param name="messages">Original messages.</param>
    /// <param name="currentTokens">Current token count.</param>
    /// <param name="maxTokens">Maximum allowed tokens.</param>
    /// <param name="contextManager">Context manager for token counting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Processed messages that fit within limit.</returns>
    Task<List<Message>> ApplyAsync(
        List<Message> messages, 
        int currentTokens, 
        int maxTokens, 
        IContextManager contextManager,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Keeps most recent messages, preserving system messages.
/// </summary>
public class KeepRecentStrategy : IContextStrategy
{
    public Task<List<Message>> ApplyAsync(
        List<Message> messages, 
        int currentTokens, 
        int maxTokens, 
        IContextManager contextManager,
        CancellationToken cancellationToken = default)
    {
        return contextManager.TruncateMessagesAsync(messages, cancellationToken);
    }
}

/// <summary>
/// Sliding window strategy: keeps first N and last M messages.
/// </summary>
public class SlidingWindowStrategy : IContextStrategy
{
    private readonly int _keepFirstCount;
    private readonly int _keepLastCount;

    /// <summary>
    /// Creates a sliding window strategy.
    /// </summary>
    /// <param name="keepFirstCount">Number of oldest messages to keep (after system).</param>
    /// <param name="keepLastCount">Number of newest messages to keep.</param>
    public SlidingWindowStrategy(int keepFirstCount = 2, int keepLastCount = 10)
    {
        _keepFirstCount = keepFirstCount;
        _keepLastCount = keepLastCount;
    }

    public async Task<List<Message>> ApplyAsync(
        List<Message> messages, 
        int currentTokens, 
        int maxTokens, 
        IContextManager contextManager,
        CancellationToken cancellationToken = default)
    {
        // Separate system messages
        var systemMessages = messages.Where(m => m.Role.Equals("system", StringComparison.OrdinalIgnoreCase)).ToList();
        var otherMessages = messages.Where(m => !m.Role.Equals("system", StringComparison.OrdinalIgnoreCase)).ToList();

        if (otherMessages.Count <= _keepFirstCount + _keepLastCount)
        {
            return messages;
        }

        // Take first N and last M
        var firstMessages = otherMessages.Take(_keepFirstCount).ToList();
        var lastMessages = otherMessages.Skip(System.Math.Max(0, otherMessages.Count - _keepLastCount)).ToList();

        // Combine: system + first + last
        var result = new List<Message>(systemMessages);
        result.AddRange(firstMessages);
        
        // Add truncation marker if messages were dropped
        if (otherMessages.Count > _keepFirstCount + _keepLastCount)
        {
            var droppedCount = otherMessages.Count - _keepFirstCount - _keepLastCount;
            result.Add(new Message("system", $"[{droppedCount} messages truncated]"));
        }
        
        result.AddRange(lastMessages);

        // Verify it fits, otherwise truncate further
        var resultTokens = await contextManager.CountTokensAsync(result, cancellationToken);
        if (resultTokens > maxTokens)
        {
            return await contextManager.TruncateMessagesAsync(result, cancellationToken);
        }

        return result;
    }
}

/// <summary>
/// Advanced context manager with configurable strategies.
/// </summary>
public class AdvancedContextManager : DefaultContextManager
{
    private readonly IContextStrategy _strategy;

    public AdvancedContextManager(
        ITokenizer tokenizer, 
        IContextStrategy strategy,
        int maxContextTokens = 4096, 
        int maxGenerationTokens = 512)
        : base(tokenizer, maxContextTokens, maxGenerationTokens)
    {
        _strategy = strategy ?? new KeepRecentStrategy();
    }

    public async Task<List<Message>> TruncateMessagesWithStrategyAsync(
        IEnumerable<Message> messages, 
        CancellationToken cancellationToken = default)
    {
        var messageList = messages.ToList();
        var currentTokens = await CountTokensAsync(messageList, cancellationToken);
        var maxTokens = MaxContextTokens - MaxGenerationTokens;

        if (currentTokens <= maxTokens)
        {
            return messageList;
        }

        return await _strategy.ApplyAsync(messageList, currentTokens, maxTokens, this, cancellationToken);
    }
}
