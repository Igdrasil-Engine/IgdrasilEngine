namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Default in-memory shader compiler registry.
/// </summary>
public sealed class ShaderCompilerLibrary : IShaderCompilerLibrary
{
    private readonly List<IShaderCompiler> _compilers = [];

    /// <summary>
    /// Initializes a new compiler library.
    /// </summary>
    public ShaderCompilerLibrary()
    {
    }

    /// <summary>
    /// Initializes a new compiler library seeded with compilers.
    /// </summary>
    /// <param name="compilers">The compilers to register.</param>
    public ShaderCompilerLibrary(IEnumerable<IShaderCompiler> compilers)
    {
        foreach (var compiler in compilers)
        {
            Register(compiler);
        }
    }

    /// <summary>
    /// Gets the registered compilers.
    /// </summary>
    public IReadOnlyList<IShaderCompiler> Compilers => _compilers;

    /// <summary>
    /// Registers a compiler in the library.
    /// </summary>
    /// <param name="compiler">The compiler to register.</param>
    public void Register(IShaderCompiler compiler)
    {
        if (compiler == null)
            throw new ArgumentNullException(nameof(compiler));

        _compilers.Add(compiler);
    }

    /// <inheritdoc />
    public bool TryResolve(ShaderCompilationRequest request, out IShaderCompiler? compiler)
    {
        ArgumentNullException.ThrowIfNull(request);

        var resolvedCompiler = _compilers
            .Where(candidate => candidate.CanCompile(request))
            .OrderByDescending(candidate => candidate.Priority)
            .ThenBy(candidate => candidate.Name, StringComparer.Ordinal)
            .FirstOrDefault();

        compiler = resolvedCompiler;
        return resolvedCompiler != null;
    }

    /// <inheritdoc />
    public IShaderCompiler Resolve(ShaderCompilationRequest request)
    {
        if (TryResolve(request, out var compiler))
            return compiler!;

        throw new ShaderCompilationException(
            $"No shader compiler is registered for backend '{request.BackendName}' and language '{request.Language}'.");
    }

    /// <inheritdoc />
    public ShaderCompilationResult Compile(ShaderCompilationRequest request) =>
        Resolve(request).Compile(request);
}
