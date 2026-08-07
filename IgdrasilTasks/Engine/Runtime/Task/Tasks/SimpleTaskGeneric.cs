namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Простая реализация задачи с использованием делегатов, возвращающая результат
/// </summary>
/// <typeparam name="T">Тип результата задачи</typeparam>
public class SimpleTask<T> : ITask<T>
{
    /// <summary>
    /// Делегат задачи
    /// </summary>
    private readonly Func<T> _task;
    /// <summary>
    /// Условие выполнения задачи
    /// </summary>
    private readonly Func<bool> _condition;
    /// <summary>
    /// Условие истечения срока задачи
    /// </summary>
    private readonly Func<bool> _expires;
    /// <summary>
    /// Результат выполнения задачи
    /// </summary>
    private T? _result;

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "SimpleTask<T>";
    /// <summary>
    /// Нужно ли ждать завершения задачи
    /// </summary>
    public bool NeedWait { get; set; }
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    /// <summary>
    /// Категория задачи
    /// </summary>
    public TaskCategory Category { get; set; } = TaskCategory.General;
    /// <summary>
    /// Токен отмены задачи
    /// </summary>
    public CancellationToken? CancellationToken { get; set; }
    /// <summary>
    /// Результат выполнения задачи
    /// </summary>
    public T Result => _result!;

    /// <summary>
    /// Создает простую задачу с результатом
    /// </summary>
    /// <param name="task">Делегат задачи</param>
    /// <param name="condition">Условие выполнения задачи</param>
    /// <param name="expires">Условие истечения срока задачи</param>
    /// <param name="needWait">Нужно ли ждать завершения задачи</param>
    public SimpleTask(Func<T> task, Func<bool> condition, Func<bool> expires, bool needWait)
    {
        _task = task;
        _condition = condition;
        _expires = expires;
        NeedWait = needWait;
    }

    /// <summary>
    /// Выполняет задачу и сохраняет результат
    /// </summary>
    public void Execute() => _result = _task.Invoke();
    /// <summary>
    /// Проверяет, можно ли выполнить задачу
    /// </summary>
    /// <returns>True, если задачу можно выполнить, иначе False</returns>
    public bool CanExecute() => _condition.Invoke();
    /// <summary>
    /// Проверяет, истек ли срок задачи
    /// </summary>
    /// <returns>True, если срок задачи истек, иначе False</returns>
    public bool IsExpired() => _expires.Invoke();
    /// <summary>
    /// Вызывается при отмене задачи
    /// </summary>
    public void OnCancel() { }
}
