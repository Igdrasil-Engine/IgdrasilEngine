using IgdrasilEngine.Engine.AI.Text.Conversation;

namespace IgdrasilEngine.Engine.AI.Text.Network;

/// <summary>
/// Интерфейс для фильтрации сообщений в мультиагентной сети.
/// </summary>
public interface IMessageFilter
{
    /// <summary>
    /// Проверяет, должен ли агент получить сообщение.
    /// </summary>
    /// <param name="message">Сообщение для проверки.</param>
    /// <param name="agentName">Имя агента-получателя.</param>
    /// <param name="context">Дополнительный контекст (метаданные).</param>
    /// <returns>True, если сообщение должно быть доставлено агенту.</returns>
    bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null);
}

/// <summary>
/// Фильтр, который всегда пропускает все сообщения.
/// </summary>
public class PassThroughFilter : IMessageFilter
{
    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        return true;
    }
}

/// <summary>
/// Фильтр по имени отправителя или получателя.
/// </summary>
public class NameFilter : IMessageFilter
{
    private readonly HashSet<string> _allowedNames;
    private readonly bool _checkSender;

    /// <summary>
    /// Создаёт фильтр по именам.
    /// </summary>
    /// <param name="allowedNames">Разрешённые имена.</param>
    /// <param name="checkSender">Проверять отправителя (true) или получателя (false).</param>
    public NameFilter(IEnumerable<string> allowedNames, bool checkSender = true)
    {
        _allowedNames = new HashSet<string>(allowedNames, StringComparer.OrdinalIgnoreCase);
        _checkSender = checkSender;
    }

    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        if (_checkSender)
        {
            return _allowedNames.Contains(message.Role);
        }
        else
        {
            return _allowedNames.Contains(agentName);
        }
    }
}

/// <summary>
/// Фильтр по содержимому сообщения (ключевые слова, теги).
/// </summary>
public class ContentFilter : IMessageFilter
{
    private readonly HashSet<string> _keywords;
    private readonly bool _requireAll;

    /// <summary>
    /// Создаёт фильтр по содержимому.
    /// </summary>
    /// <param name="keywords">Ключевые слова для поиска.</param>
    /// <param name="requireAll">Требовать все ключевые слова (true) или хотя бы одно (false).</param>
    public ContentFilter(IEnumerable<string> keywords, bool requireAll = false)
    {
        _keywords = new HashSet<string>(keywords, StringComparer.OrdinalIgnoreCase);
        _requireAll = requireAll;
    }

    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        if (_requireAll)
        {
            return _keywords.All(kw => message.Content.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            return _keywords.Any(kw => message.Content.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }
    }
}

/// <summary>
/// Фильтр по задаче/топику из контекста.
/// </summary>
public class TaskFilter : IMessageFilter
{
    private readonly HashSet<string> _allowedTasks;

    /// <summary>
    /// Создаёт фильтр по задачам.
    /// </summary>
    /// <param name="allowedTasks">Разрешённые задачи/топики.</param>
    public TaskFilter(IEnumerable<string> allowedTasks)
    {
        _allowedTasks = new HashSet<string>(allowedTasks, StringComparer.OrdinalIgnoreCase);
    }

    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        if (context == null || !context.TryGetValue("task", out var taskObj))
            return false;

        var task = taskObj?.ToString() ?? "";
        return _allowedTasks.Contains(task);
    }
}

/// <summary>
/// Фильтр по "дальности" (временной или пространственной).
/// </summary>
public class DistanceFilter : IMessageFilter
{
    private readonly int _maxDistance;
    private readonly string _distanceKey;

    /// <summary>
    /// Создаёт фильтр по дальности.
    /// </summary>
    /// <param name="maxDistance">Максимальная дальность.</param>
    /// <param name="distanceKey">Ключ в контексте для получения дальности (по умолчанию "distance").</param>
    public DistanceFilter(int maxDistance, string distanceKey = "distance")
    {
        _maxDistance = maxDistance;
        _distanceKey = distanceKey;
    }

    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        if (context == null || !context.TryGetValue(_distanceKey, out var distanceObj))
            return true; // Если дальность не указана, пропускаем

        if (distanceObj is int distance)
        {
            return distance <= _maxDistance;
        }

        return true;
    }
}

/// <summary>
/// Композитный фильтр, объединяющий несколько фильтров логикой AND или OR.
/// </summary>
public class CompositeFilter : IMessageFilter
{
    private readonly List<IMessageFilter> _filters;
    private readonly bool _requireAll;

    /// <summary>
    /// Создаёт композитный фильтр.
    /// </summary>
    /// <param name="filters">Список фильтров.</param>
    /// <param name="requireAll">Требовать выполнения всех (AND) или хотя бы одного (OR).</param>
    public CompositeFilter(IEnumerable<IMessageFilter> filters, bool requireAll = true)
    {
        _filters = filters.ToList();
        _requireAll = requireAll;
    }

    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        if (_filters.Count == 0)
            return true;

        if (_requireAll)
        {
            return _filters.All(f => f.ShouldReceive(message, agentName, context));
        }
        else
        {
            return _filters.Any(f => f.ShouldReceive(message, agentName, context));
        }
    }
}

/// <summary>
/// Кастомный фильтр с пользовательской функцией.
/// </summary>
public class CustomFilter : IMessageFilter
{
    private readonly Func<Message, string, IDictionary<string, object>?, bool> _predicate;

    /// <summary>
    /// Создаёт кастомный фильтр.
    /// </summary>
    /// <param name="predicate">Функция фильтрации.</param>
    public CustomFilter(Func<Message, string, IDictionary<string, object>?, bool> predicate)
    {
        _predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
    }

    public bool ShouldReceive(Message message, string agentName, IDictionary<string, object>? context = null)
    {
        return _predicate(message, agentName, context);
    }
}
