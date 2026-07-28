namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Задача с истекающим сроком действия
/// </summary>
public class ExpirableTask : ITask
{
    /// <summary>
    /// Создает задачу с истекающим сроком действия
    /// </summary>
    private readonly Action _task;
    /// <summary>
    /// Условие выполнения задачи
    /// </summary>
    private readonly Func<bool> _condition;
    /// <summary>
    /// Время истечения задачи
    /// </summary>
    private readonly DateTime _time;

    /// <summary>
    /// Создает задачу с истекающим сроком действия
    /// </summary>
    /// <param name="task">Действие задачи</param>
    /// <param name="condition">Условие выполнения задачи</param>
    /// <param name="time">Время истечения задачи</param>
    /// <param name="needWait">Флаг, указывающий, нужно ли ждать завершения задачи</param>
    public ExpirableTask(Action task, Func<bool> condition, DateTime time, bool needWait)
    {
        _task = task;
        _condition = condition;
        _time = time;
        NeedWait = needWait;
    }

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "ExpirableTask";
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public bool NeedWait { get; set; }

    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public void Execute() => _task.Invoke();

    /// <summary>
    /// Проверяет, можно ли выполнить задачу
    /// </summary>
    /// <returns>True, если задачу можно выполнить, иначе False</returns>
    public bool CanExecute() => _condition.Invoke();

    /// <summary>
    /// Проверяет, истекло ли время задачи
    /// </summary>
    /// <returns>True, если время задачи истекло, иначе False</returns>
    public bool IsExpired() => DateTime.Now > _time;

    /// <summary>
    /// Проверяет равенство с другой задачей
    /// </summary>
    /// <param name="other">Другая задача для сравнения</param>
    /// <returns>True, если задачи равны, иначе False</returns>
    protected bool Equals(ExpirableTask other) => 
        _task.Equals(other._task) && _condition.Equals(other._condition) && _time.Equals(other._time);

    /// <summary>
    /// Проверяет равенство с другим объектом
    /// </summary>
    /// <param name="obj">Другой объект для сравнения</param>
    /// <returns>True, если объекты равны, иначе False</returns>
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ExpirableTask)obj);
    }

    /// <summary>
    /// Получает хеш-код задачи
    /// </summary>
    /// <returns>Хеш-код задачи</returns>
    public override int GetHashCode() => HashCode.Combine(_task, _condition, _time);
}