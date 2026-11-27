namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>How an executable was obtained for a cache acquisition.</summary>
public enum ProgramCacheOrigin
{
    /// <summary>The source was compiled by the driver.</summary>
    Source,
    /// <summary>A verified device binary was loaded from disk.</summary>
    Binary,
    /// <summary>An executable was retained from the live context cache.</summary>
    Memory
}
