using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockGraphicsPipeline : IGraphicsPipeline
{
    public MockGraphicsPipeline()
        : this(new MockRenderContext())
    {
    }

    public MockGraphicsPipeline(MockRenderContext context)
    {
        MockContext = context;
    }

    public MockRenderContext MockContext { get; }

    public IRenderContext Context => MockContext;

    public int LoadCount { get; private set; }

    public int InitCount { get; private set; }

    public int CleanupCount { get; private set; }

    public GameWindow? LoadedWindow { get; private set; }

    public void OnLoad(GameWindow window)
    {
        LoadCount++;
        LoadedWindow = window;
    }

    public void Cleanup()
    {
        CleanupCount++;
    }

    public void OnInit(ref Silk.NET.Windowing.WindowOptions options)
    {
        InitCount++;
    }
}
