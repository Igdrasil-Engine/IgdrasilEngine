namespace IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

/// <summary>
/// Describes how higher-level orchestration wants to choose a render path.
/// </summary>
public sealed class RenderPathSelectionRequest
{
    /// <summary>
    /// Initializes a new render path selection request.
    /// </summary>
    /// <param name="executionMode">The required execution mode.</param>
    /// <param name="preferredKinds">Optional preferred render path kinds in descending preference order.</param>
    public RenderPathSelectionRequest(
        RenderPathExecutionMode executionMode = RenderPathExecutionMode.Any,
        IReadOnlyList<RenderPathKind>? preferredKinds = null)
    {
        ExecutionMode = executionMode;
        PreferredKinds = preferredKinds ?? [];
    }

    /// <summary>
    /// Gets the required execution mode.
    /// </summary>
    public RenderPathExecutionMode ExecutionMode { get; }

    /// <summary>
    /// Gets optional preferred render path kinds in descending preference order.
    /// </summary>
    public IReadOnlyList<RenderPathKind> PreferredKinds { get; }
}
