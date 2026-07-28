namespace IgdrasilEngine.Engine.Exceptions;

/// <summary>
/// Исключение, выбрасываемое при отмене задачи
/// </summary>
public class TaskCancelledException : OperationCanceledException
{   
    /// <summary>
    /// Инициализирует новый экземпляр исключения TaskCancelledException
    /// </summary>
    public TaskCancelledException() : base("Task was cancelled") { }
    /// <summary>
    /// Инициализирует новый экземпляр исключения TaskCancelledException с указанным сообщением
    /// </summary>
    /// <param name="message">Сообщение исключения</param>
    public TaskCancelledException(string message) : base(message) { }
}
