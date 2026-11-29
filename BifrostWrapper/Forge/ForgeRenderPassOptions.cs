namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Independent load/store operations and clear values for one rendering pass.</summary>
public sealed record ForgeRenderPassOptions
{
    /// <summary>Color load operation; clear color comes from ForgeView.</summary>
    public ForgeAttachmentLoadOperation ColorLoad { get; init; } = ForgeAttachmentLoadOperation.Clear;
    /// <summary>Depth load operation.</summary>
    public ForgeAttachmentLoadOperation DepthLoad { get; init; } = ForgeAttachmentLoadOperation.Clear;
    /// <summary>Stencil load operation.</summary>
    public ForgeAttachmentLoadOperation StencilLoad { get; init; } = ForgeAttachmentLoadOperation.Clear;
    /// <summary>Whether color remains available after the pass.</summary>
    public ForgeAttachmentStoreOperation ColorStore { get; init; } = ForgeAttachmentStoreOperation.Store;
    /// <summary>Whether depth remains available after the pass.</summary>
    public ForgeAttachmentStoreOperation DepthStore { get; init; } = ForgeAttachmentStoreOperation.Store;
    /// <summary>Whether stencil remains available after the pass.</summary>
    public ForgeAttachmentStoreOperation StencilStore { get; init; } = ForgeAttachmentStoreOperation.Store;
    /// <summary>Depth clear value in [0,1]; use zero for reversed depth.</summary>
    public float ClearDepth { get; init; } = 1;
    /// <summary>Stencil clear value.</summary>
    public uint ClearStencil { get; init; }

    /// <summary>Validates operations and finite clear depth.</summary>
    public void Validate()
    {
        if (!Enum.IsDefined(ColorLoad) || !Enum.IsDefined(DepthLoad) || !Enum.IsDefined(StencilLoad)
            || !Enum.IsDefined(ColorStore) || !Enum.IsDefined(DepthStore) || !Enum.IsDefined(StencilStore))
            throw new ArgumentOutOfRangeException(nameof(ColorLoad));
        if (!float.IsFinite(ClearDepth) || ClearDepth < 0 || ClearDepth > 1) throw new ArgumentOutOfRangeException(nameof(ClearDepth));
    }
}
