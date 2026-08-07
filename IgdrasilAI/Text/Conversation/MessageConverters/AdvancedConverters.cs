using System.Text.Json;

namespace IgdrasilEngine.Engine.AI.Text.Conversation.MessageConverters;

/// <summary>
/// ChatML формат, используемый OpenAI и другими моделями.
/// </summary>
public class ChatMLConverter : IMessageConverter<string>
{
    public string Encode(Message message)
    {
        var role = NormalizeRole(message.Role);
        return JsonSerializer.Serialize(new { role, content = message.Content });
    }

    public Message Decode(string data)
    {
        try
        {
            using var doc = JsonDocument.Parse(data);
            var root = doc.RootElement;

            var role = root.TryGetProperty("role", out var roleEl)
                ? roleEl.GetString() ?? "user"
                : "user";
            var content = root.TryGetProperty("content", out var contentEl)
                ? contentEl.GetString() ?? ""
                : "";

            return new Message(NormalizeRole(role), content);
        }
        catch
        {
            return new Message("user", data);
        }
    }

    public string DecodeDelta(string data) => data;

    private static string NormalizeRole(string role)
    {
        return role.ToLowerInvariant() switch
        {
            "system" => "system",
            "assistant" or "agent" or "ai" => "assistant",
            _ => "user"
        };
    }
}

/// <summary>
/// Формат для instruct-моделей.
/// </summary>
public class InstructConverter : IMessageConverter<string>
{
    private const string InstructPrefix = "### Instruction:\n";
    private const string ResponsePrefix = "### Response:\n";

    public string Encode(Message message)
    {
        if (IsRole(message, "system"))
            return message.Content;

        if (IsRole(message, "assistant") || IsRole(message, "agent"))
            return $"{ResponsePrefix}{message.Content}";

        return $"{InstructPrefix}{message.Content}\n{ResponsePrefix}";
    }

    public Message Decode(string data)
    {
        if (data.StartsWith(InstructPrefix, StringComparison.Ordinal))
        {
            var content = data[InstructPrefix.Length..];
            var responseIndex = content.IndexOf(ResponsePrefix, StringComparison.Ordinal);
            if (responseIndex > 0)
                content = content[..responseIndex].Trim();

            return new Message("user", content);
        }

        if (data.StartsWith(ResponsePrefix, StringComparison.Ordinal))
        {
            var content = data[ResponsePrefix.Length..].Trim();
            return new Message("assistant", content);
        }

        return new Message("system", data);
    }

    public string DecodeDelta(string data) => data;

    private static bool IsRole(Message message, string role) =>
        message.Role.Equals(role, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Alpaca формат.
/// </summary>
public class AlpacaConverter : IMessageConverter<string>
{
    public string Encode(Message message)
    {
        if (IsRole(message, "system"))
        {
            return "Below is an instruction that describes a task. Write a response that appropriately completes the request.\n\n";
        }

        if (IsRole(message, "assistant"))
            return $"### Response:\n{message.Content}\n\n";

        return $"### Instruction:\n{message.Content}\n\n";
    }

    public Message Decode(string data)
    {
        if (data.Contains("### Instruction:"))
        {
            var content = data.Split("### Instruction:")[1].Split("### Response:")[0].Trim();
            return new Message("user", content);
        }

        if (data.Contains("### Response:"))
        {
            var content = data.Split("### Response:")[1].Trim();
            return new Message("assistant", content);
        }

        return new Message("system", data.Trim());
    }

    public string DecodeDelta(string data) => data;

    private static bool IsRole(Message message, string role) =>
        message.Role.Equals(role, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Llama-2 chat формат.
/// </summary>
public class Llama2ChatConverter : IMessageConverter<string>
{
    private const string SystemStart = "[INST] <<SYS>>\n";
    private const string SystemEnd = "\n<</SYS>>\n\n";
    private const string InstructStart = "[INST] ";
    private const string InstructEnd = " [/INST]";

    public string Encode(Message message)
    {
        if (IsRole(message, "system"))
            return $"{SystemStart}{message.Content}{SystemEnd}";

        if (IsRole(message, "assistant"))
            return $" {message.Content} ";

        return $"{InstructStart}{message.Content}{InstructEnd}";
    }

    public Message Decode(string data)
    {
        if (data.Contains(SystemStart))
        {
            var content = data.Replace(SystemStart, "").Replace(SystemEnd, "").Trim();
            return new Message("system", content);
        }

        if (data.Contains(InstructStart))
        {
            var content = data.Replace(InstructStart, "").Replace(InstructEnd, "").Trim();
            return new Message("user", content);
        }

        return new Message("assistant", data.Trim());
    }

    public string DecodeDelta(string data) => data;

    private static bool IsRole(Message message, string role) =>
        message.Role.Equals(role, StringComparison.OrdinalIgnoreCase);
}