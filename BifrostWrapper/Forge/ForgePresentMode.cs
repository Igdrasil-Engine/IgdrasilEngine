namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Window presentation policy. Explicit modes override VerticalSync and fail if unsupported.</summary>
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
