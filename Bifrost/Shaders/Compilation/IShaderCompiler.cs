namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Defines a backend-aware compiler capable of lowering a shader stage into a runtime artifact.
/// </summary>
public interface IShaderCompiler
{
    /// <summary>
    /// Gets the human-readable compiler name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the backend name served by the compiler.
    /// </summary>
    string BackendName { get; }

    /// <summary>
    /// Gets the priority used when multiple compilers can handle the same request.
    /// </summary>
    int Priority { get; }

    /// <summary>
    /// Determines whether the compiler can handle the specified request.
    /// </summary>
    /// <param name="request">The compilation request to inspect.</param>
    /// <returns><see langword="true"/> when the compiler can compile the request; otherwise <see langword="false"/>.</returns>
    bool CanCompile(ShaderCompilationRequest request);

    /// <summary>
    /// Compiles the specified shader request.
    /// </summary>
    /// <param name="request">The request to compile.</param>
    /// <returns>The compilation result.</returns>
    ShaderCompilationResult Compile(ShaderCompilationRequest request);
}
