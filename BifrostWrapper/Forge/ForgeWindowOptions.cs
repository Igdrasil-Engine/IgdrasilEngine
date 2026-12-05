namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Native Forge window and frame scheduler settings.</summary>
public sealed record ForgeWindowOptions
{
    public string Title { get; init; } = "Bifrost Forge";
    public uint Width { get; init; } = 960;
    public uint Height { get; init; } = 640;
    public uint FramesInFlight { get; init; } = 2;
    /// <summary>Requested swapchain image count, 1..8. The surface may clamp this count; distinct from FramesInFlight.</summary>
    public uint PreferredImageCount { get; init; } = 3;
    public bool Resizable { get; init; } = true;
    public bool VerticalSync { get; init; } = true;
    /// <summary>Preferred presentation mode, or Automatic to follow VerticalSync. Unavailable preferences fall back to supported modes.</summary>
    public ForgePresentMode PresentMode { get; init; } = ForgePresentMode.Automatic;
    public ForgeWindowMode Mode { get; init; } = ForgeWindowMode.Windowed;
    public ForgeWindowBorder Border { get; init; } = ForgeWindowBorder.Normal;
    public ForgeWindowState InitialState { get; init; } = ForgeWindowState.Normal;
    public int X { get; init; } = 100;
    public int Y { get; init; } = 100;
    public int MonitorIndex { get; init; }
    public int RefreshRate { get; init; } = 60;
}
