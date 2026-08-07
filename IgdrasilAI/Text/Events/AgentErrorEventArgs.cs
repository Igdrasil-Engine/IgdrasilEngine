namespace IgdrasilEngine.Engine.AI.Text.Events;

public class AgentErrorEventArgs(
    Exception exception,
    string context,
    bool canContinue = false
) : EventArgs
{
    public Exception Exception => exception;
    public string Context => context;
    public bool CanContinue => canContinue;
}