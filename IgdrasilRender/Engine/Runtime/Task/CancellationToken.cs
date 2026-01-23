using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Runtime.Task;

public class CancellationToken
{
    private volatile bool _isCancelled;
    
    public bool IsCancelled => _isCancelled;
    
    public void Cancel() => _isCancelled = true;
    
    public void ThrowIfCancelled()
    {
        if (_isCancelled)
            throw new TaskCancelledException();
    }
}
