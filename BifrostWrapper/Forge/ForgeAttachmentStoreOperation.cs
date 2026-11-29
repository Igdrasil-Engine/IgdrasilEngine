namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>How a pass preserves an attachment.</summary>
public enum ForgeAttachmentStoreOperation
{
    /// <summary>Preserves contents for later passes or sampling.</summary>
    Store,
    /// <summary>Contents become undefined after the pass.</summary>
    DontCare
}
