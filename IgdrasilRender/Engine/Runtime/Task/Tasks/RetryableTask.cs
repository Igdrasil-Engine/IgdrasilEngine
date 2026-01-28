namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

/// <summary>
/// Задача, которая может быть повторена при неудаче согласно заданной политике повторов
/// </summary>
public class RetryableTask : ITask
{
    /// <summary>
    /// Внутренняя задача, которая будет выполняться с возможностью повторов
    /// </summary>
    private readonly ITask _innerTask;
    /// <summary>
    /// Политика повторов
    /// </summary>
    private readonly RetryPolicy _retryPolicy;
    /// <summary>
    /// Количество попыток выполнения задачи
    /// </summary>
    private int _attemptCount;
    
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
    /// Количество попыток выполнения задачи
    /// </summary>
    public int AttemptCount => _attemptCount;
    
    /// <summary>
    /// Создает задачу с возможностью повторов
    /// </summary>
    /// <param name="innerTask">Внутренняя задача для выполнения с повторами</param>
    /// <param name="retryPolicy">Политика повторов</param>
    public RetryableTask(ITask innerTask, RetryPolicy? retryPolicy = null)
    {
        _innerTask = innerTask;
        _retryPolicy = retryPolicy ?? RetryPolicy.Default;
    }
    
    /// <summary>
    /// Выполняет задачу с учетом политики повторов
    /// </summary>
    public void Execute()
    {
        while (true)
        {
            try
            {
                _attemptCount++;
                _innerTask.Execute();
                return; // Success
            }
            catch (Exception ex)
            {
                // Check if should retry
                if (_attemptCount >= _retryPolicy.MaxRetries)
                    throw;
                
                if (_retryPolicy.ShouldRetry?.Invoke(ex) == false)
                    throw;
                
                // Wait before retry
                var delay = _retryPolicy.GetDelayForAttempt(_attemptCount);
                Thread.Sleep(delay);
            }
        }
    }
    
    /// <summary>
    /// Проверяет, может ли задача быть выполнена
    /// </summary>
    /// <returns>>True, если задача может быть выполнена; иначе false</returns>
    public bool CanExecute() => _innerTask.CanExecute();
    /// <summary>
    /// Проверяет, истекло ли время выполнения задачи
    /// </summary>
    /// <returns>True, если время выполнения задачи истекло; иначе false</returns>
    public bool IsExpired() => _innerTask.IsExpired();
    /// <summary>
    /// Отменяет выполнение задачи
    /// </summary>
    public void OnCancel() => _innerTask.OnCancel();
}
