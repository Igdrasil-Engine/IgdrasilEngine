using IgdrasilEngine.Engine.AI.Neural.Text;
using IgdrasilEngine.Engine.AI.Text.Conversation;

namespace IgdrasilEngine.Engine.AI.Text.Context;

/// <summary>
/// Default implementation of context manager using tokenizer for accurate token counting.
/// </summary>
public class DefaultContextManager : IContextManager
{
    private readonly ITokenizer _tokenizer;

    public int MaxContextTokens { get; set; }
    public int MaxGenerationTokens { get; set; }

    /// <summary>
    /// Creates a new context manager with specified token limits.
    /// </summary>
    /// <param name="tokenizer">The tokenizer to use for counting tokens.</param>
    /// <param name="maxContextTokens">Maximum tokens allowed in context (default: 4096).</param>
    /// <param name="maxGenerationTokens">Maximum tokens to reserve for generation (default: 512).</param>
    public DefaultContextManager(ITokenizer tokenizer, int maxContextTokens = 4096, int maxGenerationTokens = 512)
    {
        _tokenizer = tokenizer ?? throw new ArgumentNullException(nameof(tokenizer));
        MaxContextTokens = maxContextTokens;
        MaxGenerationTokens = maxGenerationTokens;
    }

    public async Task<int> CountTokensAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default)
    {
        var totalTokens = 0;
        foreach (var message in messages)
        {
            // Count role tokens (approximately 1-2 tokens per role)
            var roleTokens = await _tokenizer.CountTokensAsync(message.Role);
            var contentTokens = await _tokenizer.CountTokensAsync(message.Content);
            
            // Add formatting overhead (2 tokens for typical chat formats)
            totalTokens += roleTokens + contentTokens + 2;
        }
        return totalTokens;
    }

    public Task<int> CountTokensAsync(string text, CancellationToken cancellationToken = default)
    {
        return _tokenizer.CountTokensAsync(text);
    }

    public async Task<List<Message>> TruncateMessagesAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default)
    {
        var messageList = messages.ToList();
        if (messageList.Count == 0)
            return messageList;

        // Separate system messages from others
        var systemMessages = messageList.Where(m => m.Role.Equals("system", StringComparison.OrdinalIgnoreCase)).ToList();
        var otherMessages = messageList.Where(m => !m.Role.Equals("system", StringComparison.OrdinalIgnoreCase)).ToList();

        // Calculate available tokens for conversation (reserve space for generation)
        var availableTokens = MaxContextTokens - MaxGenerationTokens;

        // Always include system messages
        var systemTokens = await CountTokensAsync(systemMessages, cancellationToken);
        availableTokens -= systemTokens;

        if (availableTokens <= 0)
        {
            // If system messages alone exceed limit, just return them
            return systemMessages;
        }

        // Add messages from most recent, keeping within token limit
        var result = new List<Message>(systemMessages);
        var conversationTokens = 0;

        for (int i = otherMessages.Count - 1; i >= 0; i--)
        {
            var message = otherMessages[i];
            var messageTokens = await CountTokensAsync(new[] { message }, cancellationToken);

            if (conversationTokens + messageTokens <= availableTokens)
            {
                result.Insert(systemMessages.Count, message);
                conversationTokens += messageTokens;
            }
            else
            {
                // No more space
                break;
            }
        }

        return result;
    }

    public async Task<bool> CanFitMessageAsync(IEnumerable<Message> currentMessages, Message newMessage, CancellationToken cancellationToken = default)
    {
        var currentTokens = await CountTokensAsync(currentMessages, cancellationToken);
        var newMessageTokens = await CountTokensAsync(new[] { newMessage }, cancellationToken);
        
        return currentTokens + newMessageTokens + MaxGenerationTokens <= MaxContextTokens;
    }

    public async Task<int> GetAvailableGenerationTokensAsync(IEnumerable<Message> currentMessages, CancellationToken cancellationToken = default)
    {
        var currentTokens = await CountTokensAsync(currentMessages, cancellationToken);
        var available = MaxContextTokens - currentTokens;
        
        return System.Math.Max(0, System.Math.Min(available, MaxGenerationTokens));
    }
}
