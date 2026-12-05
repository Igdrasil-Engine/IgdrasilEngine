using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Forge;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>Serializable target, input bindings and scheduling for a Rune pass.</summary>
public sealed record ShaderPassExecution
{
    /// <summary>Named target, or Window for the acquired swapchain image.</summary>
    [SerializableField] public string Target { get; init; } = "Window";
    /// <summary>Ascending execution order; equal orders preserve declaration order.</summary>
    [SerializableField] public int Order { get; init; }
    /// <summary>Scene callback, fullscreen triangle or compute dispatch.</summary>
    [SerializableField] public ShaderPassDrawMode Draw { get; init; }
    /// <summary>Named target sampled at color binding 1, or null for the caller's texture.</summary>
    [SerializableField] public string? InputColor { get; init; }
    /// <summary>Zero-based input color attachment.</summary>
    [SerializableField] public uint InputColorIndex { get; init; }
    /// <summary>Named target sampled at depth binding 2.</summary>
    [SerializableField] public string? InputDepth { get; init; }
    /// <summary>Unsigned RG/RGBA attachment containing Object ID and Material ID in its first two channels.</summary>
    [SerializableField] public string? InputIds { get; init; }
    /// <summary>Zero-based attachment containing the ID pair.</summary>
    [SerializableField] public uint InputIdsIndex { get; init; }
    /// <summary>Load operation for every color attachment.</summary>
    [SerializableField] public ForgeAttachmentLoadOperation ColorLoad { get; init; } = ForgeAttachmentLoadOperation.Clear;
    /// <summary>Depth load operation.</summary>
    [SerializableField] public ForgeAttachmentLoadOperation DepthLoad { get; init; } = ForgeAttachmentLoadOperation.Clear;
    /// <summary>Stencil load operation.</summary>
    [SerializableField] public ForgeAttachmentLoadOperation StencilLoad { get; init; } = ForgeAttachmentLoadOperation.Clear;
    /// <summary>Color store operation.</summary>
    [SerializableField] public ForgeAttachmentStoreOperation ColorStore { get; init; } = ForgeAttachmentStoreOperation.Store;
    /// <summary>Depth store operation.</summary>
    [SerializableField] public ForgeAttachmentStoreOperation DepthStore { get; init; } = ForgeAttachmentStoreOperation.Store;
    /// <summary>Stencil store operation.</summary>
    [SerializableField] public ForgeAttachmentStoreOperation StencilStore { get; init; } = ForgeAttachmentStoreOperation.Store;
    /// <summary>Depth clear value in [0,1].</summary>
    [SerializableField] public float ClearDepth { get; init; } = 1;
    /// <summary>Stencil clear value.</summary>
    [SerializableField] public uint ClearStencil { get; init; }
    /// <summary>Compute color attachment written at storage binding 0.</summary>
    [SerializableField] public uint OutputColorIndex { get; init; }
    /// <summary>Ceils the output dimensions by Threads; otherwise uses GroupsX/Y/Z.</summary>
    [SerializableField] public bool DispatchAuto { get; init; } = true;
    /// <summary>Fixed dispatch group count X.</summary>
    [SerializableField] public uint GroupsX { get; init; } = 1;
    /// <summary>Fixed dispatch group count Y.</summary>
    [SerializableField] public uint GroupsY { get; init; } = 1;
    /// <summary>Fixed dispatch group count Z.</summary>
    [SerializableField] public uint GroupsZ { get; init; } = 1;
    /// <summary>Compute local group size X, injected into Rune main.</summary>
    [SerializableField] public uint ThreadsX { get; init; } = 8;
    /// <summary>Compute local group size Y.</summary>
    [SerializableField] public uint ThreadsY { get; init; } = 8;
    /// <summary>Compute local group size Z; automatic 2D dispatch requires one.</summary>
    [SerializableField] public uint ThreadsZ { get; init; } = 1;

    /// <summary>Creates explicit pass load/store settings.</summary>
    /// <returns>Pass options consumed by ForgeFrame.BeginPass.</returns>
    public ForgeRenderPassOptions ToPassOptions() => new()
    {
        ColorLoad = ColorLoad, DepthLoad = DepthLoad, StencilLoad = StencilLoad,
        ColorStore = ColorStore, DepthStore = DepthStore, StencilStore = StencilStore,
        ClearDepth = ClearDepth, ClearStencil = ClearStencil
    };
}
