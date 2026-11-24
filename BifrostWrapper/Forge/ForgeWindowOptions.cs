namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Native Forge window and frame scheduler settings.</summary>
public sealed record ForgeWindowOptions
{
    public string Title { get; init; } = "Bifrost Forge";
    public uint Width { get; init; } = 960;
    public uint Height { get; init; } = 640;
    public uint FramesInFlight { get; init; } = 2;
    public bool Resizable { get; init; } = true;
    public bool VerticalSync { get; init; } = true;
}
