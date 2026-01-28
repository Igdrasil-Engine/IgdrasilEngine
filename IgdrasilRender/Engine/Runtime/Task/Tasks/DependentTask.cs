namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Задача, зависящая от выполнения других задач
/// </summary>
public class DependentTask : ITask
{
    /// <summary>
    /// Внутренняя задача, выполнение которой зависит от других задач
    /// </summary>
    private readonly ITask _innerTask;
    /// <summary>
    /// Зависимости этой задачи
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
    /// Создает зависимую задачу
    /// </summary>
    /// <param name="innerTask">Внутренняя задача</param>
    /// <param name="dependencies">Зависимости задачи</param>
    public DependentTask(ITask innerTask, params ITask[] dependencies)
    {
        _innerTask = innerTask;
        _dependencies = [.. dependencies];
    }

    /// <summary>
    /// Добавляет зависимость к задаче
    /// </summary>
    /// <param name="task">Задача-зависимость</param>
    /// <returns>Текущая зависимая задача</returns>
    public DependentTask DependsOn(ITask task)
    {
        _dependencies.Add(task);
        return this;
    }
    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public void Execute() => _innerTask.Execute();

    /// <summary>
    /// Проверяет, можно ли выполнить задачу (все зависимости выполнены)
    /// </summary>
    /// <returns>Можно ли выполнить задачу</returns>
    public bool CanExecute()
    {
        // Check if all dependencies are completed
        if (!AreDependenciesMet())
            return false;

        return _innerTask.CanExecute();
    }

    /// <summary>
    /// Проверяет, истекло ли время задачи
    /// </summary>
    /// <returns>Истекло ли время задачи</returns>
    public bool IsExpired() => _innerTask.IsExpired();
    /// <summary>
    /// Отменяет задачу
    /// </summary>
    public void OnCancel() => _innerTask.OnCancel();
    /// <summary>
    /// Проверяет, выполнены ли все зависимости задачи
    /// </summary>
    /// <returns>Выполнены ли все зависимости задачи</returns>
    private bool AreDependenciesMet() => 
        _dependencies.All(d => !TaskManager.IsTaskActive(d));
}
