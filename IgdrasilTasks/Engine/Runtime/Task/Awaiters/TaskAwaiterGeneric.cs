using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Runtime.Task.Awaiters;

/// <summary>
/// Awaiter для пользовательских задач с результатом типа T
/// </summary>
/// <typeparam name="T">Тип результата задачи</typeparam>
public class TaskAwaiter<T> : INotifyCompletion
{
    /// <summary>
    /// Событие завершения задачи
    /// </summary>
    private readonly ManualResetEventSlim _completionEvent = new(false);
    /// <summary>
    /// Результат задачи
    /// </summary>
    private T? _result;
    /// <summary>
    /// Исключение, возникшее при выполнении задачи
    /// </summary>
    private Exception? _exception;
    /// <summary>
    /// Флаг завершения задачи
    /// </summary>
    public bool IsCompleted { get; private set; }
    /// <summary>
    /// Результат задачи
    /// </summary>
    public T Result
    {
        get
        {
            if (!IsCompleted)
                _completionEvent.Wait();
            
            if (_exception != null)
                throw _exception;
            
            return _result!;
        }
    }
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
    /// <returns>Результат задачи</returns>
    public T GetResult()
    {
        if (_exception != null)
            throw _exception;
        
        return _result!;
    }
    /// <summary>
    /// Получение самого awaiter'а
    /// </summary>
    /// <returns>Текущий awaiter</returns>
    public TaskAwaiter<T> GetAwaiter() => this;
    /// <summary>
    /// Устанавливает задачу как завершённую с результатом
    /// </summary>
    /// <param name="result">Результат задачи</param>
    internal void SetResult(T result)
    {
        _result = result;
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
