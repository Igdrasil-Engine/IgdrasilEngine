namespace IgdrasilEngine.Engine.Runtime.Task;

/// <summary>
/// Информация о задаче для мониторинга и отладки
/// </summary>
public class TaskInfo
{
    /// <summary>
    /// Имя задачи
    /// </summary>
    public required string Type { get; init; }
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public required TaskPriority Priority { get; init; }
    /// <summary>
    /// Категория задачи
    /// </summary>
    public required TaskCategory Category { get; init; }
    /// <summary>
    /// Время начала задачи
    /// </summary>
    public required DateTime StartTime { get; init; }
    /// <summary>
    /// Продолжительность выполнения задачи
    /// </summary>
    public TimeSpan Duration => DateTime.Now - StartTime;
    /// <summary>
    /// Зависла ли задача
    /// </summary>
    public bool IsStuck => Duration > TimeSpan.FromMinutes(5);
}
