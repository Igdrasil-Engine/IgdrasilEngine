namespace IgdrasilEngine.Engine.AI.Text.Conversation;

/// <summary>
/// История сообщений диалога.
/// </summary>
public interface IChatHistory
{
    IEnumerable<Message> Messages { get; }

    IEnumerable<Message> GetLastMessages(int messageCount) =>
        Messages.Reverse().Take(messageCount);

    void AddMessage(Message message);

    event Action<Message> OnAddMessage;
}