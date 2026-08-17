using IgdrasilEngine.Engine.Bifrost.Core;

namespace IgdrasilEngine.Engine.Bifrost.Core.Render;

/// <summary>
/// Describes a presentation frame acquired from a backend without embedding render commands.
/// </summary>
/// <param name="PresentationContext">The context that owns the frame image.</param>
/// <param name="Sequence">The monotonic frame sequence number assigned by the coordinator.</param>
/// <param name="ImageIndex">The backend-specific image index acquired for the frame.</param>
public readonly record struct RenderPresentationFrame(
    IRenderPresentationContext PresentationContext,
    ulong Sequence,
    uint ImageIndex);
