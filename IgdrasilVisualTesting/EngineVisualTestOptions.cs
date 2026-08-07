using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render;

namespace IgdrasilEngine.Testing.Visual;

public sealed class EngineVisualTestOptions
{
    public string Engine { get; init; } = "OpenGL";

    public string Title { get; init; } = "Igdrasil Visual Test";

    public bool IsVisible { get; init; }

    public IVector2 WindowSize { get; init; } = new(320, 180);

    public int FramesPerSecond { get; init; } = 30;

    public int UpdatesPerSecond { get; init; } = 30;

    public bool VSync { get; init; }

    public bool OnlyLatestLog { get; init; } = true;

    public float ViewportDepth { get; init; } = 1;

    public float ViewportNear { get; init; } = -1;

    public float ViewportFar { get; init; } = 1;

    public bool ClearBeforeRender { get; init; } = true;

    public FVector4 ClearColor { get; init; } = Colors.Black;

    public Func<IVector2, EngineVisualFrame>? FrameReader { get; init; }
}
