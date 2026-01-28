using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Runtime.Task;

/// <summary>
/// Токен отмены задачи
/// </summary>
public class CancellationToken
{
    /// <summary>
    /// Отменена ли задача
    /// </summary>
    private volatile bool _isCancelled;
    
    /// <summary>
    /// Отменена ли задача
    /// </summary>
    public bool IsCancelled => _isCancelled;
    
    /// <summary>
    /// Отменяет задачу
    /// </summary>
    public void Cancel() => _isCancelled = true;
    
    /// <summary>
    /// Выбрасывает исключение, если задача была отменена
    /// </summary>
    /// <exception cref="TaskCancelledException">Если задача была отменена</exception>
    public void ThrowIfCancelled()
    {
        if (_isCancelled)
            throw new TaskCancelledException();
    }
}
