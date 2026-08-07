namespace IgdrasilEngine.Engine.AI.Text.Commands;

/// <summary>
/// Команда для работы с памятью.
/// </summary>
public class MemoryCommand : ICommand
{
    public IReadOnlyList<string> Aliases => new[] { "memory", "память" };
    public string Description => "Позволяет получать информацию из памяти.";
    public string Help => "Существующие команды:\n" +
                          "- list - возвращает список тегов на области памяти;\n" +
                          "- read (tag) - прочитать воспоминание по тегу(тег не должен содержать двоеточия и переноса строки);\n" +
                          "- write (tag):(memory) - записать воспоминание по тегу(тег не должен содержать двоеточия и переноса строки).";
    public string? Data { get; private set; }

    private readonly Dictionary<string, string> _memories = new();

    public void Reset() => Data = null;

    public string Apply(string args)
    {
        if (args.StartsWith("list", StringComparison.InvariantCulture))
            Data = $"Теги воспоминаний:\n{string.Join("\n", _memories.Keys)}";
        else if (args.StartsWith("read", StringComparison.InvariantCulture))
        {
            var tag = args[5..];
            if (tag.Contains(':') || tag.Contains('\n'))
                Data = "Тег не должен содержать двоеточия и переноса строки!";
            else if (_memories.TryGetValue(tag, out var value))
                Data = $"Воспоминание: {value}";
            else Data = "Воспоминание не найдено!";
        }
        else if (args.StartsWith("write", StringComparison.InvariantCulture))
        {
            var data = args[6..];
            var tagIndex = data.IndexOf(':');
            var tag = tagIndex >= 0 ? data[..tagIndex] : data;
            if (tag.Contains('\n'))
                Data = "Тег не должен содержать двоеточия и переноса строки!";
            else if (tagIndex >= 0)
            {
                _memories[tag] = data[(tagIndex + 1)..];
                Data = $"Воспоминание {tag} записано!";
            }
            else
            {
                Data = "Команда неверна!";
            }
        }
        else Data = "Команда неверна!";

        return string.Empty;
    }
}