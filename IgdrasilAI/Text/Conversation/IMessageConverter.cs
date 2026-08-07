namespace IgdrasilEngine.Engine.AI.Text.Conversation;

/// <summary>
/// Конвертер сообщений в формат модели и обратно.
/// </summary>
public interface IMessageConverter<T>
{
    T Encode(Message message);
    Message Decode(T data);
    string DecodeDelta(T data);
}