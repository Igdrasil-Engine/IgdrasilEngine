namespace IgdrasilEngine.Engine.AI.Text.Conversation.MessageConverters;

public class StringMessageConverter : IMessageConverter<string>
{
    public string Encode(Message message) => $"{message.Role}: {message.Content}";

    public Message Decode(string data)
    {
        var index = data.IndexOf(':');
        if (index == -1)
            return new Message("user", data.Trim());

        var role = data[..index].Trim().ToLowerInvariant();
        var content = data[(index + 1)..].Trim();
        return new Message(role, content);
    }

    public string DecodeDelta(string data) => data;
}