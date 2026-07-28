namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;
/// <summary>
/// Задача, зависящая от выполнения других задач
/// </summary>
/// <typeparam name="T">Тип результата задачи</typeparam>
public class DependentTask<T> : ITask<T>
{
    /// <summary>
    /// Внутренняя задача, выполнение которой зависит от других задач
    /// </summary>
    private readonly ITask<T> _innerTask;
    /// <summary>
    /// Зависимости задачи
    /// </summary>
    private readonly List<ITask> _dependencies;

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name 
    { 
        get => _innerTask.Name; 
        set => _innerTask.Name = value; 
    }
    /// <summary>
    /// Нужно ли ждать завершения задачи
    /// </summary>
    public bool NeedWait => _innerTask.NeedWait;
    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public TaskPriority Priority => _innerTask.Priority;
    /// <summary>
    /// Категория задачи
    /// </summary>
    public TaskCategory Category => _innerTask.Category;
    /// <summary>
    /// Токен отмены задачи
    /// </summary>
    public CancellationToken? CancellationToken => _innerTask.CancellationToken;
    /// <summary>
    /// Результат выполнения задачи
    /// </summary>
    public T Result => _innerTask.Result;

    /// <summary>
    /// Создает зависимую задачу
    /// </summary>
    /// <param name="innerTask">Внутренняя задача</param>
    /// <param name="dependencies">Зависимости задачи</param>
    public DependentTask(ITask<T> innerTask, params ITask[] dependencies)
    {
        _innerTask = innerTask;
        _dependencies = [.. dependencies];
    }

    /// <summary>
    /// Добавляет зависимость к задаче
    /// </summary>
    /// <param name="task">Задача-зависимость</param>
    /// <returns>Текущий объект задачи с добавленной зависимостью</returns>
    public DependentTask<T> DependsOn(ITask task)
    {
        _dependencies.Add(task);
        return this;
    }
    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public void Execute() => _innerTask.Execute();
    /// <summary>
    /// Проверяет, можно ли выполнять задачу
    /// </summary>
    /// <returns>True, если задачу можно выполнять, иначе False</returns>
    public bool CanExecute()
    {
        if (!AreDependenciesMet())
            return false;

        return _innerTask.CanExecute();
    }
    /// <summary>
    /// Проверяет, истекла ли задача
    /// </summary>
    /// <returns>True, если задача истекла, иначе False</returns>
    public bool IsExpired() => _innerTask.IsExpired();
    /// <summary>
    /// Отменяет задачу
    /// </summary>
    public void OnCancel() => _innerTask.OnCancel();
    /// <summary>
    /// Проверяет, выполнены ли все зависимости задачи
    /// </summary>
    /// <returns>True, если все зависимости выполнены, иначе False</returns>
    private bool AreDependenciesMet() => _dependencies.All(d => !TaskManager.IsTaskActive(d));
}
