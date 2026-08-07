using System.Text;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Exceptions;

/// <summary>
/// Исключение для ошибок OpenCL вычислений
/// </summary>
public class ComputeException : IgdrasilException
{
    /// <summary>
    /// Код ошибки OpenCL
    /// </summary>
    public ErrorCodes ErrorCode { get; }
    
    /// <summary>
    /// Имя операции, при которой произошла ошибка
    /// </summary>
    public string OperationName { get; }
    
    /// <summary>
    /// Лог сборки программы (если есть)
    /// </summary>
    public string? BuildLog { get; }

    /// <summary>
    /// Инициализирует новое исключение ComputeException
    /// </summary>
    public ComputeException(ErrorCodes errorCode, string operationName, string? buildLog = null)
        : base(FormatMessage(errorCode, operationName, buildLog))
    {
        ErrorCode = errorCode;
        OperationName = operationName;
        BuildLog = buildLog;
    }

    /// <summary>
    /// Инициализирует новое исключение ComputeException с внутренним исключением
    /// </summary>
    public ComputeException(ErrorCodes errorCode, string operationName, Exception? innerException, string? buildLog = null)
        : base(FormatMessage(errorCode, operationName, buildLog), innerException)
    {
        ErrorCode = errorCode;
        OperationName = operationName;
        BuildLog = buildLog;
    }

    private static string FormatMessage(ErrorCodes errorCode, string operationName, string? buildLog)
    {
        var msg = $"OpenCL ошибка в '{operationName}': {errorCode}";
        if (!string.IsNullOrEmpty(buildLog))
            msg += $"\nBuild Log:\n{buildLog}";
        return msg;
    }

    public override void WriteAdditionalData(StringBuilder builder)
    {
        builder.AppendLine($"Operation: {OperationName}");
        builder.AppendLine($"ErrorCode: {ErrorCode}");
        if (!string.IsNullOrEmpty(BuildLog))
            builder.AppendLine($"BuildLog: {BuildLog}");
    }

    public override string[] AdditionalTags => ["GPU", "OpenCL", OperationName];
}
