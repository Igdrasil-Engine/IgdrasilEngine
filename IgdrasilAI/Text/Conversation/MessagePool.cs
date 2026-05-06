namespace IgdrasilEngine.Engine.AI.Text.Conversation;

/// <summary>
/// Общий пул сообщений для совместного доступа несколькими историями.
/// </summary>
public class MessagePool
{
    private readonly List<Message> _messages = [];

    public Message GetMessage(int index) => _messages[index];

    public IEnumerable<Message> GetMessages() => _messages;

    public IEnumerable<Message> GetMessages(IEnumerable<int> indices) =>
        _messages.Where((_, i) => indices.Contains(i));

    public int Count => _messages.Count;

    public void AddMessage(Message message) => _messages.Add(message);
}