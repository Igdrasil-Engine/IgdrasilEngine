namespace IgdrasilEngine.Engine.Runtime.Task;

/// <summary>
/// Приоритет задачи
/// </summary>
public enum TaskPriority
{
    Critical = 0,
    High = 1,
    Normal = 2,
    Low = 3,
    Background = 4
}

/// <summary>
/// Категория задачи
/// </summary>
public enum TaskCategory
{
    Loading,
    Compute,
    Render,
    IO,
    Network,
    General
}

/// <summary>
/// Интерфейс задачи для выполнения в системе задач
/// </summary>
public interface ITask
{
    /// <summary>
    /// Имя задачи
    /// </summary>
    string Name { get; set; }
    /// <summary>
    /// Нужно ли ждать завершения задачи
    /// </summary>
    bool NeedWait { get; }
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    TaskPriority Priority => TaskPriority.Normal;
    /// <summary>
    /// Категория задачи
    /// </summary>
    TaskCategory Category => TaskCategory.General;
    /// <summary>
    /// Токен отмены задачи
    /// </summary>
    CancellationToken? CancellationToken => null;
    
    /// <summary>
    /// Выполнить задачу
    /// </summary>
    void Execute();
    /// <summary>
    /// Можно ли выполнить задачу
    /// </summary>
    /// <returns>True, если задачу можно выполнить</returns>
    bool CanExecute();
    /// <summary>
    /// Истекло ли время жизни задачи
    /// </summary>
    /// <returns>True, если время жизни задачи истекло</returns>
    bool IsExpired();
    /// <summary>
    /// Отменить задачу
    /// </summary>
    void OnCancel() { }
}

/// <summary>
/// Интерфейс задачи с возвращаемым результатом
/// </summary>
/// <typeparam name="T">Тип результата задачи</typeparam>
public interface ITask<out T> : ITask
{
    /// <summary>
    /// Результат задачи
    /// </summary>
    T Result { get; }
}

/// <summary>
/// Интерфейс задачи с отчетом о прогрессе
/// </summary>
public interface IProgressReportingTask : ITask
{
    /// <summary>
    /// Прогресс выполнения задачи (от 0.0 до 1.0)
    /// </summary>
    float Progress { get; }
    /// <summary>
    /// Текущая операция задачи
    /// </summary>
    string CurrentOperation { get; }
}

/// <summary>
/// Интерфейс для сброса состояния объекта
/// </summary>
public interface IResettable
{
    /// <summary>
    /// Сбросить состояние объекта
    /// </summary>
    void Reset();
}