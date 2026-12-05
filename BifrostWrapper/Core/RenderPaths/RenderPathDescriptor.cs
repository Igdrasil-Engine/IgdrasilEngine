using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;

namespace IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

/// <summary>
/// Describes one backend-specific rendering path that higher-level orchestration can select.
/// </summary>
public sealed class RenderPathDescriptor
{
    /// <summary>
    /// Initializes a new render path descriptor.
    /// </summary>
    /// <param name="id">The stable render path identifier.</param>
    /// <param name="name">The human-readable render path name.</param>
    /// <param name="kind">The render path kind.</param>
    /// <param name="priority">The selection priority. Higher values win.</param>
    /// <param name="supportedModes">The execution modes supported by the path.</param>
    /// <param name="requiredFeatures">Logical-device features required by the path.</param>
    /// <param name="requiredExtensions">Backend-specific extension names required by the path.</param>
    /// <param name="isAvailable">Whether the path is currently available for the active backend state.</param>
    public RenderPathDescriptor(
        string id,
        string name,
        RenderPathKind kind,
        int priority,
        IReadOnlyList<RenderPathExecutionMode> supportedModes,
        LogicalDeviceFeatureRequirements? requiredFeatures = null,
        IReadOnlyList<string>? requiredExtensions = null,
        bool isAvailable = true)
    {
        Id = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException("Render path id is required.", nameof(id)) : id;
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Render path name is required.", nameof(name)) : name;
        Kind = kind;
        Priority = priority;
        SupportedModes = supportedModes ?? throw new ArgumentNullException(nameof(supportedModes));
        RequiredFeatures = requiredFeatures ?? new LogicalDeviceFeatureRequirements();
        RequiredExtensions = requiredExtensions ?? [];
        IsAvailable = isAvailable;
    }

    /// <summary>
    /// Gets the stable render path identifier.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the human-readable render path name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the render path kind.
    /// </summary>
    public RenderPathKind Kind { get; }

    /// <summary>
    /// Gets the selection priority. Higher values win.
    /// </summary>
    public int Priority { get; }

    /// <summary>
    /// Gets the execution modes supported by the path.
    /// </summary>
    public IReadOnlyList<RenderPathExecutionMode> SupportedModes { get; }

    /// <summary>
    /// Gets the logical-device features required by the path.
    /// </summary>
    public LogicalDeviceFeatureRequirements RequiredFeatures { get; }

    /// <summary>
    /// Gets the backend-specific extension names required by the path.
    /// </summary>
    public IReadOnlyList<string> RequiredExtensions { get; }

    /// <summary>
    /// Gets a value indicating whether the path is currently available.
    /// </summary>
    public bool IsAvailable { get; }

    /// <summary>
    /// Returns <see langword="true"/> when the descriptor supports the requested execution mode.
    /// </summary>
    /// <param name="executionMode">The requested execution mode.</param>
    /// <returns><see langword="true"/> when the mode is supported; otherwise <see langword="false"/>.</returns>
    public bool SupportsExecutionMode(RenderPathExecutionMode executionMode) =>
        executionMode == RenderPathExecutionMode.Any
        || SupportedModes.Contains(RenderPathExecutionMode.Any)
        || SupportedModes.Contains(executionMode);
}
