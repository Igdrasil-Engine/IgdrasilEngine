namespace IgdrasilEngine.Engine.Exceptions;

public class EngineTaskException : Exception
{
    public EngineTaskException()
    {
    }

    public EngineTaskException(string? message) : base(message)
    {
    }

    public EngineTaskException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}