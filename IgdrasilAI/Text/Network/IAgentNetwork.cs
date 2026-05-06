using IgdrasilEngine.Engine.AI.Text.Conversation;

namespace IgdrasilEngine.Engine.AI.Text.Network;

/// <summary>
/// Событие, когда агент отправляет сообщение в сеть.
/// </summary>
public class NetworkMessageEventArgs : EventArgs
{
    public string SenderName { get; }
    public Message Message { get; }
    public IDictionary<string, object> Context { get; }

    public NetworkMessageEventArgs(string senderName, Message message, IDictionary<string, object>? context = null)
    {
        SenderName = senderName;
        Message = message;
        Context = context ?? new Dictionary<string, object>();
    }
}

/// <summary>
/// Интерфейс для мультиагентной сети.
/// </summary>
public interface IAgentNetwork
{
    /// <summary>
    /// Регистрирует агента в сети.
    /// </summary>
    void RegisterAgent(string agentName, IMessageFilter? filter = null);

    /// <summary>
    /// Отменяет регистрацию агента.
    /// </summary>
    void UnregisterAgent(string agentName);

    /// <summary>
    /// Регистрирует пользователя в сети.
    /// </summary>
    void RegisterUser(string userName);

    /// <summary>
    /// Отменяет регистрацию пользователя.
    /// </summary>
    void UnregisterUser(string userName);

    /// <summary>
    /// Отправляет сообщение в сеть (доступно всем агентам с учётом фильтров).
    /// </summary>
    Task BroadcastMessageAsync(string senderName, Message message, IDictionary<string, object>? context = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отправляет сообщение конкретному агенту.
    /// </summary>
    Task SendMessageToAgentAsync(string senderName, string recipientAgent, Message message, IDictionary<string, object>? context = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает сообщения для конкретного агента с учётом фильтров.
    /// </summary>
    Task<List<Message>> GetMessagesForAgentAsync(string agentName, int maxMessages = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает всех зарегистрированных агентов.
    /// </summary>
    IEnumerable<string> GetRegisteredAgents();

    /// <summary>
    /// Получает всех зарегистрированных пользователей.
    /// </summary>
    IEnumerable<string> GetRegisteredUsers();

    /// <summary>
    /// Событие, вызываемое при отправке сообщения в сеть.
    /// </summary>
    event EventHandler<NetworkMessageEventArgs>? OnMessageBroadcast;

    /// <summary>
    /// Событие, вызываемое при отправке сообщения конкретному агенту.
    /// </summary>
    event EventHandler<NetworkMessageEventArgs>? OnDirectMessage;
}
