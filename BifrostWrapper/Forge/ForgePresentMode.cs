namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Window presentation policy. Supported explicit modes override VerticalSync; unavailable preferences use the adapter fallback order.</summary>
public enum ForgePresentMode
{
    /// <summary>Selects a mode using VerticalSync and the adapter's preference order.</summary>
    Automatic = -1,
    /// <summary>Presents immediately; tearing is possible.</summary>
    Immediate = 0,
    /// <summary>Replaces queued frames, showing the latest frame at refresh.</summary>
    Mailbox = 1,
    /// <summary>Queues frames for display refresh.</summary>
    Fifo = 2,
    /// <summary>Uses refresh ordering, allowing late frames to present immediately.</summary>
    FifoRelaxed = 3
}
