namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A reusable compute pipeline. Dispatch snapshots retain it through the GPU frame fence.</summary>
public sealed class ForgeComputeProgram : ForgeParameterizedObject
{
    /// <summary>Required format of the destination color attachment.</summary>
    public ForgeRenderTargetColorFormat OutputFormat { get; }
    internal bool RequiresIdTexture { get; }
    internal ForgeComputeProgram(ulong handle, ForgeContext context, ForgeRenderTargetColorFormat format, ForgeParameterLayout layout, bool requiresIds) : base(handle,context,layout,true)
    { OutputFormat = format; RequiresIdTexture = requiresIds; }
}
