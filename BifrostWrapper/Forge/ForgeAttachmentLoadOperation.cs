namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>How a pass initializes an attachment.</summary>
public enum ForgeAttachmentLoadOperation
{
    /// <summary>Preserves previously stored contents.</summary>
    Load,
    /// <summary>Clears to the pass clear value.</summary>
    Clear,
    /// <summary>Previous contents become undefined.</summary>
    DontCare
}
