namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Простая реализация задачи с использованием делегатов
/// </summary>
public class SimpleTask : ITask
{
    /// <summary>
    /// Делегат задачи
    /// </summary>
    private readonly Action _task;
    /// <summary>
    /// Условие выполнения задачи
    /// </summary>
    private readonly Func<bool> _condition;
    /// <summary>
    /// Условие истечения срока задачи
    /// </summary>
    private readonly Func<bool> _expires;

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "SimpleTask";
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
    /// Создает простую задачу
    /// </summary>
    /// <param name="task">Делегат задачи</param>
    /// <param name="condition">Условие выполнения задачи</param>
    /// <param name="expires">Условие истечения срока задачи</param>
    /// <param name="needWait">Нужно ли ждать завершения задачи</param>
    public SimpleTask(Action task, Func<bool> condition, Func<bool> expires, bool needWait)
    {
        _task = task;
        _condition = condition;
        _expires = expires;
        NeedWait = needWait;
    }

    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public void Execute() => _task.Invoke();

    /// <summary>
    /// Проверяет, можно ли выполнить задачу
    /// </summary>
    /// <returns>True если задачу можно выполнить, иначе False</returns>
    public bool CanExecute() => _condition.Invoke();

    /// <summary>
    /// Проверяет, истек ли срок задачи
    /// </summary>
    /// <returns>True если срок задачи истек, иначе False</returns>
    public bool IsExpired() => _expires.Invoke();

    /// <summary>
    /// Вызывается при отмене задачи
    /// </summary>
    public void OnCancel() { }

    /// <summary>
    /// Проверяет равенство с другим объектом
    /// </summary>
    /// <param name="other">Другой объект для сравнения</param>
    /// <returns>True если объекты равны, иначе False</returns>
    protected bool Equals(SimpleTask other) => 
        _task.Equals(other._task) && _condition.Equals(other._condition) && _expires.Equals(other._expires);
    
    /// <summary>
    /// Проверяет равенство с другим объектом
    /// </summary>
    /// <param name="obj">Другой объект для сравнения</param>
    /// <returns>True если объекты равны, иначе False</returns>
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((SimpleTask)obj);
    }
    /// <summary>
    /// Получает хеш-код объекта
    /// </summary>
    /// <returns>Хеш-код объекта</returns>
    public override int GetHashCode() => HashCode.Combine(_task, _condition, _expires);
}