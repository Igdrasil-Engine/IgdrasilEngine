using System.Collections.Concurrent;
using IgdrasilEngine.Engine.AI.Text.Conversation;
using IgdrasilEngine.Engine.AI.Text.Conversation.ChatHistories;

namespace IgdrasilEngine.Engine.AI.Text.Network;

/// <summary>
/// Реализация мультиагентной, мультипользовательской сети с синхронизацией.
/// Использует MessagePool и SharedChatHistory для координации.
/// </summary>
public class AgentNetwork : IAgentNetwork
{
    private readonly MessagePool _messagePool;
    private readonly ConcurrentDictionary<string, IMessageFilter> _agentFilters;
    private readonly ConcurrentDictionary<string, SharedChatHistory> _agentHistories;
    private readonly HashSet<string> _registeredUsers;
    private readonly SemaphoreSlim _writeLock;
    private readonly object _registrationLock = new();

    public event EventHandler<NetworkMessageEventArgs>? OnMessageBroadcast;
    public event EventHandler<NetworkMessageEventArgs>? OnDirectMessage;

    /// <summary>
    /// Создаёт новую агентную сеть.
    /// </summary>
    /// <param name="messagePool">Общий пул сообщений. Если null, создаётся новый.</param>
    public AgentNetwork(MessagePool? messagePool = null)
    {
        _messagePool = messagePool ?? new MessagePool();
        _agentFilters = new ConcurrentDictionary<string, IMessageFilter>();
        _agentHistories = new ConcurrentDictionary<string, SharedChatHistory>();
        _registeredUsers = new HashSet<string>();
        _writeLock = new SemaphoreSlim(1, 1);
    }

    public void RegisterAgent(string agentName, IMessageFilter? filter = null)
    {
        if (string.IsNullOrWhiteSpace(agentName))
            throw new ArgumentException("Agent name cannot be empty", nameof(agentName));

        lock (_registrationLock)
        {
            // Создаём фильтр (по умолчанию пропускает всё)
            var actualFilter = filter ?? new PassThroughFilter();
            _agentFilters[agentName] = actualFilter;

            // Создаём SharedChatHistory для агента
            if (!_agentHistories.ContainsKey(agentName))
            {
                _agentHistories[agentName] = new SharedChatHistory(_messagePool);
            }
        }
    }

    public void UnregisterAgent(string agentName)
    {
        lock (_registrationLock)
        {
            _agentFilters.TryRemove(agentName, out _);
            _agentHistories.TryRemove(agentName, out _);
        }
    }

    public void RegisterUser(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("User name cannot be empty", nameof(userName));

        lock (_registrationLock)
        {
            _registeredUsers.Add(userName);
        }
    }

    public void UnregisterUser(string userName)
    {
        lock (_registrationLock)
        {
            _registeredUsers.Remove(userName);
        }
    }

    public async Task BroadcastMessageAsync(
        string senderName, 
        Message message, 
        IDictionary<string, object>? context = null, 
        CancellationToken cancellationToken = default)
    {
        // Только один может писать в историю в момент времени
        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            // Добавляем сообщение в пул
            var messageIndex = _messagePool.Count;
            _messagePool.AddMessage(message);

            // Рассылаем всем агентам с учётом фильтров
            foreach (var agentName in _agentFilters.Keys)
            {
                if (_agentFilters.TryGetValue(agentName, out var filter) &&
                    filter.ShouldReceive(message, agentName, context))
                {
                    // Добавляем индекс сообщения в историю агента
                    if (_agentHistories.TryGetValue(agentName, out var history))
                    {
                        history.AddExistingMessage(messageIndex);
                    }
                }
            }

            // Уведомляем подписчиков
            OnMessageBroadcast?.Invoke(this, new NetworkMessageEventArgs(senderName, message, context));
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task SendMessageToAgentAsync(
        string senderName, 
        string recipientAgent, 
        Message message, 
        IDictionary<string, object>? context = null, 
        CancellationToken cancellationToken = default)
    {
        if (!_agentFilters.ContainsKey(recipientAgent))
            throw new ArgumentException($"Agent '{recipientAgent}' is not registered", nameof(recipientAgent));

        // Только один может писать в историю в момент времени
        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            // Добавляем сообщение в пул
            var messageIndex = _messagePool.Count;
            _messagePool.AddMessage(message);

            // Проверяем фильтр агента
            if (_agentFilters.TryGetValue(recipientAgent, out var filter) &&
                filter.ShouldReceive(message, recipientAgent, context))
            {
                // Добавляем в историю конкретного агента
                if (_agentHistories.TryGetValue(recipientAgent, out var history))
                {
                    history.AddExistingMessage(messageIndex);
                }
            }

            // Уведомляем подписчиков
            OnDirectMessage?.Invoke(this, new NetworkMessageEventArgs(senderName, message, context));
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public Task<List<Message>> GetMessagesForAgentAsync(
        string agentName, 
        int maxMessages = 10, 
        CancellationToken cancellationToken = default)
    {
        if (!_agentHistories.TryGetValue(agentName, out var history))
        {
            return Task.FromResult(new List<Message>());
        }

        var messages = history.Messages.Reverse().Take(maxMessages).Reverse().ToList();
        return Task.FromResult(messages);
    }

    public IEnumerable<string> GetRegisteredAgents()
    {
        return _agentFilters.Keys.ToList();
    }

    public IEnumerable<string> GetRegisteredUsers()
    {
        lock (_registrationLock)
        {
            return _registeredUsers.ToList();
        }
    }

    /// <summary>
    /// Получает историю конкретного агента.
    /// </summary>
    public SharedChatHistory? GetAgentHistory(string agentName)
    {
        _agentHistories.TryGetValue(agentName, out var history);
        return history;
    }

    /// <summary>
    /// Обновляет фильтр агента.
    /// </summary>
    public void UpdateAgentFilter(string agentName, IMessageFilter filter)
    {
        if (_agentFilters.ContainsKey(agentName))
        {
            _agentFilters[agentName] = filter ?? new PassThroughFilter();
        }
    }

    /// <summary>
    /// Получает количество сообщений в пуле.
    /// </summary>
    public int TotalMessageCount => _messagePool.Count;
}
