namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Represents a shader compilation failure.
/// </summary>
public class ShaderCompilationException : Exception
{
    /// <summary>
    /// Initializes a new shader compilation exception.
    /// </summary>
    public ShaderCompilationException()
    {
    }

    /// <summary>
    /// Initializes a new shader compilation exception with a message.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ShaderCompilationException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new shader compilation exception with a message and inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ShaderCompilationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
