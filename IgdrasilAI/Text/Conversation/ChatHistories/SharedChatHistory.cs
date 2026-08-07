namespace IgdrasilEngine.Engine.AI.Text.Conversation.ChatHistories;

/// <summary>
/// История чата с ссылками на общий пул сообщений.
/// </summary>
public class SharedChatHistory(MessagePool pool) : IChatHistory
{
    private readonly List<int> _messageIndices = [];

    public IEnumerable<Message> Messages => pool.GetMessages(_messageIndices);

    public void AddMessage(Message message)
    {
        _messageIndices.Add(pool.Count);
        pool.AddMessage(message);
        OnAddMessage?.Invoke(message);
    }

    public bool AddExistingMessage(int index)
    {
        if (index >= pool.Count)
            return false;

        _messageIndices.Add(index);
        OnAddMessage?.Invoke(pool.GetMessage(index));
        return true;
    }

    public event Action<Message>? OnAddMessage;
}