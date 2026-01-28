using System.Text;
using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Scripting.Exceptions;

/// <summary>
/// Исключение, возникающее при ошибке выполнения скрипта
/// </summary>
public class ScriptExecutionException : IgdrasilException
{
    /// <summary>
    /// Исходный текст скрипта
    /// </summary>
    public string? ScriptSource { get; }
    
    /// <summary>
    /// Номер строки, где произошла ошибка
    /// </summary>
    public int? LineNumber { get; }
    
    /// <summary>
    /// Контекст выполнения (локальные переменные и т.д.)
    /// </summary>
    public ExecutionContext? Context { get; }

    /// <summary>
    /// Создает новое исключение выполнения скрипта
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="scriptSource">Исходный текст скрипта</param>
    /// <param name="lineNumber">Номер строки ошибки</param>
    /// <param name="context">Контекст выполнения</param>
    /// <param name="innerException">Внутреннее исключение</param>
    public ScriptExecutionException(
        string message,
        string? scriptSource = null,
        int? lineNumber = null,
        ExecutionContext? context = null,
        Exception? innerException = null)
        : base(FormatMessage(message, lineNumber), innerException)
    {
        ScriptSource = scriptSource;
        LineNumber = lineNumber;
        Context = context;
    }

    private static string FormatMessage(string message, int? lineNumber)
    {
        if (lineNumber.HasValue)
        {
            return $"Script execution error at line {lineNumber}: {message}";
        }
        return $"Script execution error: {message}";
    }

    public override void WriteAdditionalData(StringBuilder builder)
    {
        if (LineNumber.HasValue)
            builder.AppendLine($"Line Number: {LineNumber}");
        
        if (!string.IsNullOrEmpty(ScriptSource))
            builder.AppendLine($"Script Source Length: {ScriptSource.Length} characters");
        
        if (Context != null)
        {
            builder.AppendLine($"Elapsed Time: {Context.ElapsedMilliseconds}ms");
            builder.AppendLine($"Local Variables: {Context.LocalVariables.Count}");
            
            if (!string.IsNullOrEmpty(Context.StackTrace))
                builder.AppendLine($"Stack Trace: {Context.StackTrace}");
        }
    }

    public override string[] AdditionalTags => ["Script", "Execution", "Runtime"];
}

/// <summary>
/// Контекст выполнения скрипта для отладки
/// </summary>
public record ExecutionContext
{
    /// <summary>
    /// Локальные переменные
    /// </summary>
    public IReadOnlyDictionary<string, object?> LocalVariables { get; init; } = new Dictionary<string, object?>();
    
    /// <summary>
    /// Stack trace
    /// </summary>
    public string? StackTrace { get; init; }
    
    /// <summary>
    /// Время выполнения до ошибки (мс)
    /// </summary>
    public long ElapsedMilliseconds { get; init; }
}
