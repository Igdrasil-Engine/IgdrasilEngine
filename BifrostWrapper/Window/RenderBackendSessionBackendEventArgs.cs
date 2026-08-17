using IgdrasilEngine.Engine.Bifrost.Core;

namespace IgdrasilEngine.Engine.Bifrost.Window;

/// <summary>
/// Contains backend transition information for a render backend session.
/// </summary>
public sealed class RenderBackendSessionBackendEventArgs(
    string engineName,
    IRenderBackend? previousBackend,
    IRenderBackend? backend)
{
    /// <summary>
    /// Gets the engine name associated with the transition.
    /// </summary>
    public string EngineName { get; } = engineName;

    /// <summary>
    /// Gets the backend active before the transition.
    /// </summary>
    public IRenderBackend? PreviousBackend { get; } = previousBackend;

    /// <summary>
    /// Gets the backend active after the transition.
    /// </summary>
    public IRenderBackend? Backend { get; } = backend;
}
