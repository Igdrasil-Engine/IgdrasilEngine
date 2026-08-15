using IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;

namespace IgdrasilEngine.Engine.Bifrost.Window;

/// <summary>
/// Contains device-session transition information for a render backend session.
/// </summary>
public sealed class RenderBackendSessionDeviceSessionEventArgs(
    string engineName,
    RenderDeviceSession? previousDeviceSession,
    RenderDeviceSession? deviceSession)
{
    /// <summary>
    /// Gets the engine name associated with the transition.
    /// </summary>
    public string EngineName { get; } = engineName;

    /// <summary>
    /// Gets the previously active device session.
    /// </summary>
    public RenderDeviceSession? PreviousDeviceSession { get; } = previousDeviceSession;

    /// <summary>
    /// Gets the newly active device session.
    /// </summary>
    public RenderDeviceSession? DeviceSession { get; } = deviceSession;
}
