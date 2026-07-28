using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Runtime.Task.Awaiters;
/// <summary>
/// Awaiter для пользовательских задач
/// </summary>
public class TaskAwaiter : INotifyCompletion
{
    /// <summary>
    /// Событие завершения задачи
    /// </summary>
    private readonly ManualResetEventSlim _completionEvent = new(false);
    /// <summary>
    /// Исключение, возникшее при выполнении задачи
    /// </summary>
    private Exception? _exception;
    /// <summary>
    /// Флаг завершения задачи
    /// </summary>
    public bool IsCompleted { get; private set; }
    /// <summary>
    /// Регистрация продолжения задачи
    /// </summary>
    /// <param name="continuation">Действие, вызываемое при завершении задачи</param>
    public void OnCompleted(Action continuation)
    {
        if (IsCompleted)
        {
            continuation();
        }
        else
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                _completionEvent.Wait();
                continuation();
            });
        }
    }
    /// <summary>
    /// Получение результата задачи
    /// </summary>
    public void GetResult()
    {
        if (!IsCompleted)
            _completionEvent.Wait();
        
        if (_exception != null)
            throw _exception;
    }
    /// <summary>
    /// Получение самого awaiter'а
    /// </summary>
    /// <returns>Возвращает текущий awaiter</returns>
    public TaskAwaiter GetAwaiter() => this;
    /// <summary>
    /// Устанавливает задачу как завершённую
    /// </summary>
    internal void SetComplete()
    {
        IsCompleted = true;
        _completionEvent.Set();
    }
    /// <summary>
    /// Устанавливает задачу как завершённую с ошибкой
    /// </summary>
    /// <param name="exception">Исключение, возникшее при выполнении задачи</param>
    internal void SetException(Exception exception)
    {
        _exception = exception;
        IsCompleted = true;
        _completionEvent.Set();
    }
}
