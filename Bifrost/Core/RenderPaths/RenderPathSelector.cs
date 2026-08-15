namespace IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

/// <summary>
/// Selects the best compatible render path from a backend-provided descriptor set.
/// </summary>
public static class RenderPathSelector
{
    /// <summary>
    /// Returns compatible render paths ordered from best to worst candidate.
    /// </summary>
    /// <param name="renderPaths">The available backend render paths.</param>
    /// <param name="request">The selection request.</param>
    /// <returns>The ordered compatible render paths.</returns>
    public static IReadOnlyList<RenderPathDescriptor> GetCompatiblePaths(
        IReadOnlyList<RenderPathDescriptor> renderPaths,
        RenderPathSelectionRequest? request = null)
    {
        ArgumentNullException.ThrowIfNull(renderPaths);

        var selectionRequest = request ?? new RenderPathSelectionRequest();
        var preferredKinds = selectionRequest.PreferredKinds
            .Select((kind, index) => (kind, index))
            .ToDictionary(item => item.kind, item => item.index);

        return renderPaths
            .Where(path => path.IsAvailable)
            .Where(path => path.SupportsExecutionMode(selectionRequest.ExecutionMode))
            .OrderBy(path => preferredKinds.TryGetValue(path.Kind, out var index) ? index : int.MaxValue)
            .ThenByDescending(path => path.Priority)
            .ThenBy(path => path.Id, StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>
    /// Selects the best compatible render path or throws when none are available.
    /// </summary>
    /// <param name="renderPaths">The available backend render paths.</param>
    /// <param name="request">The selection request.</param>
    /// <returns>The selected render path.</returns>
    public static RenderPathDescriptor SelectBest(
        IReadOnlyList<RenderPathDescriptor> renderPaths,
        RenderPathSelectionRequest? request = null)
    {
        var compatiblePaths = GetCompatiblePaths(renderPaths, request);
        if (compatiblePaths.Count > 0)
            return compatiblePaths[0];

        throw new InvalidOperationException("No compatible render path is available for the requested execution mode.");
    }
}
