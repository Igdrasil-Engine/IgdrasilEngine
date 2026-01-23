namespace IgdrasilEngine.Engine.Exceptions;

public class TaskCancelledException : OperationCanceledException
{
    public TaskCancelledException() : base("Task was cancelled") { }
    public TaskCancelledException(string message) : base(message) { }
}
