namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Асинхронная задача, выполняющая переданную функцию и возвращающая результат типа T
/// </summary>
/// <typeparam name="T">Тип результата задачи</typeparam>
public class AsyncTask<T> : ITask<T>
{
    /// <summary>
    /// Функция, выполняющая асинхронную операцию и возвращающая результат типа T
    /// </summary>
    private readonly Func<Task<T>> _asyncTask;
    /// <summary>
    /// Условие выполнения задачи
    /// </summary>
    private readonly Func<bool> _condition;
    /// <summary>
    /// Условие истечения срока действия задачи
    /// </summary>
    private readonly Func<bool> _expires;
    /// <summary>
    /// Результат выполнения задачи
    /// </summary>
    private T? _result;

    /// <summary>
    /// Имя задачи
    /// </summary>
    public string Name { get; set; } = "AsyncTask<T>";
    /// <summary>
    /// Флаг, указывающий, нужно ли ждать завершения задачи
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
    /// Создает асинхронную задачу с заданной функцией, условием выполнения и истечения срока действия
    /// </summary>
    /// <param name="asyncTask">Функция, выполняющая асинхронную операцию и возвращающая результат типа T</param>
    /// <param name="needWait">Флаг, указывающий, нужно ли ждать завершения задачи</param>
    public AsyncTask(Func<System.Threading.Tasks.Task<T>> asyncTask, bool needWait = false)
    {
        _asyncTask = asyncTask;
        _condition = () => true;
        _expires = () => false;
        NeedWait = needWait;
    }

    /// <summary>
    /// Выполняет асинхронную задачу и сохраняет результат
    /// </summary>
    public void Execute()
    {
        var task = _asyncTask();
        task.Wait();
        _result = task.Result;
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
    /// Обрабатывает отмену задачи
    /// </summary>
    public void OnCancel() { }
}
