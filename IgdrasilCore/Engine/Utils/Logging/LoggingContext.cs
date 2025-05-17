namespace IgdrasilEngine.Engine.Utils.Logging;

public class LoggingContext(params TextWriter[] writers) : IDisposable
{
    private readonly List<TextWriter> _writers = [..writers];
    public LoggingLevel Level { get; set; } = LoggingLevel.Default;
    
    public void AddWriter(TextWriter writer) => _writers.Add(writer);
    public void WriteLine(string message)
    {
        foreach (var writer in _writers)
        {
            writer.WriteLine(message);
            writer.Flush();
        }
    }
    
    public void Write(string message)
    {
        foreach (var writer in _writers)
        {
            writer.Write(message);
            writer.Flush();
        }
    }

    public void Dispose()
    {
        foreach (var writer in _writers)
            writer.Dispose();
    }
}