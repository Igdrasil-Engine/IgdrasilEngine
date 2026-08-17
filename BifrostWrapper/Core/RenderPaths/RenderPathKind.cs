namespace IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

/// <summary>
/// Describes the broad rendering strategy implemented by a render path.
/// </summary>
public enum RenderPathKind
{
    /// <summary>
    /// A path that relies on modern dynamic rendering APIs.
    /// </summary>
    DynamicRendering,

    /// <summary>
    /// A path that uses explicit legacy render pass objects.
    /// </summary>
    LegacyRenderPass,

    /// <summary>
    /// A path intended for transfer-only or preprocessing workloads.
    /// </summary>
    TransferOnly,

    /// <summary>
    /// A path intended for compute-driven rendering or GPU work submission.
    /// </summary>
    ComputeDriven
}
