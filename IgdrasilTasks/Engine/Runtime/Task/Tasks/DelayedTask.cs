namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Задача, выполняемая с задержкой и имеющая срок годности
/// </summary>
public class DelayedTask : ITask
{
    /// <summary>
    /// Задача для выполнения
    /// </summary>
    private readonly Action _task;
    /// <summary>
    /// Время, после которого задача может быть выполнена
    /// </summary>
    private readonly DateTime _time;
    /// <summary>
    /// Функция, определяющая истечение срока годности задачи
    /// </summary>
    private readonly Func<bool> _expires;
    
    public DateTime Time => _time;

    /// <summary>
    /// Создает отложенную задачу
    /// </summary>
    /// <param name="task">Задача для выполнения</param>
    /// <param name="time">Время, после которого задача может быть выполнена</param>
    /// <param name="expires">Функция, определяющая истечение срока годности задачи</param>
    /// <param name="needWait">Флаг, указывающий, нужно ли ждать завершения задачи</param>
    public DelayedTask(Action task, DateTime time, Func<bool> expires, bool needWait)
    {
        _task = task;
        _time = time;
        _expires = expires;
        NeedWait = needWait;
    }

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "DelayedTask";
    /// <summary>
    /// Флаг, указывающий, нужно ли ждать завершения задачи
    /// </summary>
    public bool NeedWait { get; set; }
    /// <summary>Worker category receiving this task after its deadline.</summary>
    public TaskCategory Category { get; set; } = TaskCategory.General;
    /// <summary>Priority among ready tasks.</summary>
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    /// <summary>Cancellation checked before execution.</summary>
    public CancellationToken? CancellationToken { get; set; }


    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public void Execute() => _task.Invoke();
    /// <summary>
    /// Проверяет, можно ли выполнить задачу
    /// </summary>
    /// <returns>True, если задачу можно выполнить, иначе False</returns>
    public bool CanExecute() => DateTime.Now >= _time;
    /// <summary>
    /// Проверяет, истек ли срок годности задачи
    /// </summary>
    /// <returns>True, если срок годности истек, иначе False</returns>
    public bool IsExpired() => _expires.Invoke();

    /// <summary>
    /// Проверяет равенство с другим объектом
    /// </summary>
    /// <param name="other">Другой объект для сравнения</param>
    /// <returns>True, если объекты равны, иначе False</returns>
    protected bool Equals(DelayedTask other) => 
        _task.Equals(other._task) && _time.Equals(other._time) && _expires.Equals(other._expires);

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
        return Equals((DelayedTask)obj);
    }

    /// <summary>
    /// Получает хеш-код объекта
    /// </summary>
    /// <returns>Хеш-код объекта</returns>
    public override int GetHashCode() => HashCode.Combine(_task, _time, _expires);
}