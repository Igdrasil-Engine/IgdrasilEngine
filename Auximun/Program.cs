using IgdrasilEngine.Engine.Graphics;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using static IgdrasilEngine.Engine.IgdrasilEngine;

Initialize(new WindowOptions{
    API = GraphicsAPI.None,
    Position = new Vector2D<int>(100, 100),
    Size = new Vector2D<int>(1280, 720),
    Title = "Game",
    WindowBorder = WindowBorder.Fixed,
    FramesPerSecond = 60,
    UpdatesPerSecond = 60,
    PreferredDepthBufferBits = 32,
    VideoMode = VideoMode.Default,
    VSync = false
}, RenderEngine.OpenGL, 8);



Start("Init");