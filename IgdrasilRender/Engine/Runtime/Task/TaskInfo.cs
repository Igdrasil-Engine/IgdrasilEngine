namespace IgdrasilEngine.Engine.Runtime.Task;

public class TaskInfo
{
    public required string Type { get; init; }
    public required TaskPriority Priority { get; init; }
    public required TaskCategory Category { get; init; }
    public required DateTime StartTime { get; init; }
    public TimeSpan Duration => DateTime.Now - StartTime;
    public bool IsStuck => Duration > TimeSpan.FromMinutes(5);
}
