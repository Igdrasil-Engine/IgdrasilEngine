namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Represents a registry of backend shader compilers.
/// </summary>
public interface IShaderCompilerLibrary
{
    /// <summary>
    /// Gets the registered compilers.
    /// </summary>
    IReadOnlyList<IShaderCompiler> Compilers { get; }

    /// <summary>
    /// Attempts to resolve a compiler for the specified request.
    /// </summary>
    /// <param name="request">The request to resolve.</param>
    /// <param name="compiler">The resolved compiler when available.</param>
    /// <returns><see langword="true"/> when a compiler is found; otherwise <see langword="false"/>.</returns>
    bool TryResolve(ShaderCompilationRequest request, out IShaderCompiler? compiler);

    /// <summary>
    /// Resolves a compiler for the specified request or throws when no compiler matches.
    /// </summary>
    /// <param name="request">The request to resolve.</param>
    /// <returns>The resolved compiler.</returns>
    IShaderCompiler Resolve(ShaderCompilationRequest request);

    /// <summary>
    /// Compiles the specified request using the best matching registered compiler.
    /// </summary>
    /// <param name="request">The request to compile.</param>
    /// <returns>The compilation result.</returns>
    ShaderCompilationResult Compile(ShaderCompilationRequest request);
}
