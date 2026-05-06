namespace IgdrasilEngine.Engine.AI.Text.Events;

public class CommandExecutedEventArgs(
    string commandName,
    string arguments,
    string result,
    string? data,
    TimeSpan executionTime
) : EventArgs
{
    public string CommandName => commandName;
    public string Arguments => arguments;
    public string Result => result;
    public string? Data => data;
    public TimeSpan ExecutionTime => executionTime;
}