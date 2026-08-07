namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Асинхронная задача для выполнения в таск-менеджере
/// </summary>
public class AsyncTask : ITask
{
    /// <summary>
    /// Функция, выполняющая асинхронную задачу
    /// </summary>
    private readonly Func<System.Threading.Tasks.Task> _asyncTask;
    /// <summary>
    /// Условие выполнения задачи
    /// </summary>
    private readonly Func<bool> _condition;
    /// <summary>
    /// Условие истечения срока действия задачи
    /// </summary>
    private readonly Func<bool> _expires;
    /// <summary>
    /// Запущенная задача
    /// </summary>
    private System.Threading.Tasks.Task? _runningTask;

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "AsyncTask";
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
    /// Создает асинхронную задачу
    /// </summary>
    /// <param name="asyncTask">Функция, выполняющая асинхронную задачу</param>
    /// <param name="needWait">Нужно ли ждать завершения задачи</param>
    public AsyncTask(Func<System.Threading.Tasks.Task> asyncTask, bool needWait = false)
    {
        _asyncTask = asyncTask;
        _condition = () => true;
        _expires = () => false;
        NeedWait = needWait;
    }
    /// <summary>
    /// Выполняет задачу
    /// </summary>
    public void Execute()
    {
        _runningTask = _asyncTask();
        _runningTask.Wait();
    }

    /// <summary>
    /// Проверяет, можно ли выполнить задачу
    /// </summary>
    /// <returns>True, если задачу можно выполнить, иначе False</returns>
    public bool CanExecute() => _condition();
    /// <summary>
    /// Проверяет, истек ли срок действия задачи
    /// </summary>
    /// <returns>True, если срок действия задачи истек, иначе False</returns>
    public bool IsExpired() => _expires();
    /// <summary>
    /// Вызывается при отмене задачи
    /// </summary>
    public void OnCancel() { }
}
