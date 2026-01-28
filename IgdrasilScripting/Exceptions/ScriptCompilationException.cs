using System.Text;
using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Scripting.Exceptions;

/// <summary>
/// Исключение, возникающее при ошибке компиляции скрипта
/// </summary>
public class ScriptCompilationException : IgdrasilException
{
    /// <summary>
    /// Исходный текст скрипта
    /// </summary>
    public string ScriptSource { get; }
    
    /// <summary>
    /// Номер строки ошибки
    /// </summary>
    public int? LineNumber { get; }
    
    /// <summary>
    /// Номер колонки ошибки
    /// </summary>
    public int? ColumnNumber { get; }
    
    /// <summary>
    /// Дополнительная информация об ошибке
    /// </summary>
    public string? DiagnosticInfo { get; }

    /// <summary>
    /// Создает новое исключение компиляции скрипта
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="scriptSource">Исходный текст скрипта</param>
    /// <param name="lineNumber">Номер строки ошибки</param>
    /// <param name="columnNumber">Номер колонки ошибки</param>
    /// <param name="diagnosticInfo">Дополнительная информация</param>
    /// <param name="innerException">Внутреннее исключение</param>
    public ScriptCompilationException(
        string message,
        string scriptSource = "",
        int? lineNumber = null,
        int? columnNumber = null,
        string? diagnosticInfo = null,
        Exception? innerException = null)
        : base(FormatMessage(message, lineNumber, columnNumber), innerException)
    {
        ScriptSource = scriptSource;
        LineNumber = lineNumber;
        ColumnNumber = columnNumber;
        DiagnosticInfo = diagnosticInfo;
    }

    private static string FormatMessage(string message, int? lineNumber, int? columnNumber)
    {
        if (lineNumber.HasValue && columnNumber.HasValue)
        {
            return $"Script compilation error at line {lineNumber}, column {columnNumber}: {message}";
        }
        if (lineNumber.HasValue)
        {
            return $"Script compilation error at line {lineNumber}: {message}";
        }
        return $"Script compilation error: {message}";
    }

    public override void WriteAdditionalData(StringBuilder builder)
    {
        if (LineNumber.HasValue)
            builder.AppendLine($"Line Number: {LineNumber}");
        
        if (ColumnNumber.HasValue)
            builder.AppendLine($"Column Number: {ColumnNumber}");
        
        if (!string.IsNullOrEmpty(DiagnosticInfo))
            builder.AppendLine($"Diagnostic Info: {DiagnosticInfo}");
        
        if (!string.IsNullOrEmpty(ScriptSource))
            builder.AppendLine($"Script Source Length: {ScriptSource.Length} characters");
    }

    public override string[] AdditionalTags => ["Script", "Compilation"];
}
