using IgdrasilEngine.Engine.AI.Text.Conversation;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.AI.Text.Network;

/// <summary>
/// Обёртка над Agent для работы в мультиагентной сети.
/// Автоматически синхронизирует сообщения с сетью.
/// </summary>
public class NetworkAgent<T>
{
    private readonly Agent<T> _agent;
    private readonly IAgentNetwork _network;
    private readonly string _agentName;
    private readonly ILogger _logger;
    private readonly IDictionary<string, object> _context;

    public Agent<T> Agent => _agent;
    public string Name => _agentName;

    /// <summary>
    /// События агента (делегируются из внутреннего Agent).
    /// </summary>
    public event Action<AgentState, AgentState>? OnStateChanged
    {
        add => _agent.OnStateChanged += value;
        remove => _agent.OnStateChanged -= value;
    }

    public event Action<string>? OnGeneratedText
    {
        add => _agent.OnGeneratedText += value;
        remove => _agent.OnGeneratedText -= value;
    }

    public event Action<Events.CommandExecutedEventArgs>? OnCommandExecuted
    {
        add => _agent.OnCommandExecuted += value;
        remove => _agent.OnCommandExecuted -= value;
    }

    public event Action<Events.AgentErrorEventArgs>? OnError
    {
        add => _agent.OnError += value;
        remove => _agent.OnError -= value;
    }

    /// <summary>
    /// Создаёт сетевого агента.
    /// </summary>
    public NetworkAgent(
        Agent<T> agent, 
        IAgentNetwork network, 
        string agentName, 
        ILogger logger,
        IDictionary<string, object>? context = null)
    {
        _agent = agent ?? throw new ArgumentNullException(nameof(agent));
        _network = network ?? throw new ArgumentNullException(nameof(network));
        _agentName = agentName ?? throw new ArgumentNullException(nameof(agentName));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _context = context ?? new Dictionary<string, object>();

        // Подписываемся на генерацию текста агента
        _agent.OnGeneratedText += OnAgentGeneratedText;
    }

    /// <summary>
    /// Отправляет пользовательское сообщение в сеть и агенту.
    /// </summary>
    public async Task SendUserMessageAsync(string userName, string content, CancellationToken cancellationToken = default)
    {
        var message = Message.User(content);

        // Добавляем локально в агента
        _agent.AddMessage(message);

        // Отправляем в сеть для других агентов
        var context = new Dictionary<string, object>(_context)
        {
            ["sender_type"] = "user",
            ["sender_name"] = userName
        };

        await _network.BroadcastMessageAsync(userName, message, context, cancellationToken);
        _logger.Info($"User '{userName}' -> Network: {content}");
    }

    /// <summary>
    /// Запускает генерацию ответа агента.
    /// </summary>
    public async Task GenerateResponseAsync(CancellationToken cancellationToken = default)
    {
        await _agent.GenerateAsync(cancellationToken);
    }

    /// <summary>
    /// Синхронизирует историю с сетью (получает новые сообщения).
    /// </summary>
    public async Task SyncWithNetworkAsync(int maxMessages = 10, CancellationToken cancellationToken = default)
    {
        var networkMessages = await _network.GetMessagesForAgentAsync(_agentName, maxMessages, cancellationToken);

        // TODO: Интеллектуальное слияние (не дублировать существующие)
        foreach (var message in networkMessages)
        {
            _agent.AddMessage(message);
        }

        _logger.Debug($"Agent '{_agentName}' synced {networkMessages.Count} messages from network");
    }

    /// <summary>
    /// Отправляет сообщение конкретному агенту в сети.
    /// </summary>
    public async Task SendMessageToAgentAsync(string recipientAgent, string content, CancellationToken cancellationToken = default)
    {
        var message = new Message(_agentName, content);

        var context = new Dictionary<string, object>(_context)
        {
            ["sender_type"] = "agent",
            ["recipient"] = recipientAgent
        };

        await _network.SendMessageToAgentAsync(_agentName, recipientAgent, message, context, cancellationToken);
        _logger.Info($"Agent '{_agentName}' -> Agent '{recipientAgent}': {content}");
    }

    /// <summary>
    /// Обработчик генерации текста: отправляет в сеть.
    /// </summary>
    private async void OnAgentGeneratedText(string text)
    {
        // Когда агент сгенерировал ответ, отправляем его в сеть
        var message = new Message(_agentName, text);

        var context = new Dictionary<string, object>(_context)
        {
            ["sender_type"] = "agent"
        };

        try
        {
            await _network.BroadcastMessageAsync(_agentName, message, context);
            _logger.Debug($"Agent '{_agentName}' broadcasted response to network");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to broadcast agent message: {ex.Message}");
        }
    }

    /// <summary>
    /// Получает метрики агента.
    /// </summary>
    public Metrics.IAgentMetrics Metrics => _agent.Metrics;

    /// <summary>
    /// Обновляет контекст агента.
    /// </summary>
    public void UpdateContext(string key, object value)
    {
        _context[key] = value;
    }

    /// <summary>
    /// Сбрасывает состояние агента.
    /// </summary>
    public void Reset()
    {
        _agent.Reset();
    }
}
