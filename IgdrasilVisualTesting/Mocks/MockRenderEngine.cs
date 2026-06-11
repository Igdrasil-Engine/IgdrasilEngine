using IgdrasilEngine.Engine.Graphics;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public static class MockRenderEngine
{
    public const string Name = "Mock";

    public static MockGraphicsPipeline? LastPipeline { get; private set; }

    public static void Register(string name = Name, Func<MockGraphicsPipeline>? factory = null)
    {
        if (GameWindow.RenderEngines.Contains(name))
            GameWindow.RemoveRenderEngine(name);

        GameWindow.AddRenderEngine(name, _ =>
        {
            LastPipeline = factory?.Invoke() ?? new MockGraphicsPipeline();
            return LastPipeline;
        });
    }
}
