namespace IgdrasilEngine.Engine.Runtime;

public static class TaskManager
{
    private static readonly Queue<IExecutable> _tasks = new();

    public static void AddTask(IExecutable executable)
    {
        _tasks.Enqueue(executable);
    }
    
    public static void Start()
    {
        while (_tasks.TryDequeue(out var task))
            task.Execute();
    }
}