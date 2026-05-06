namespace IgdrasilEngine.Engine.AI.Text.Conversation.ChatHistories;

/// <summary>
/// Простая история чата, основанная на общем пуле сообщений.
/// </summary>
public class SimpleChatHistory(MessagePool pool) : IChatHistory
{
    public IEnumerable<Message> Messages => pool.GetMessages();

    public void AddMessage(Message message)
    {
        pool.AddMessage(message);
        OnAddMessage?.Invoke(message);
    }

    public event Action<Message>? OnAddMessage;
}