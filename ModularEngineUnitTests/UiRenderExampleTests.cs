using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.Rendering;
using IgdrasilEngine.Engine.Render.UI.Systems;

namespace ModularEngineUnitTests;

[TestFixture]
public class UiRenderExampleTests
{
    [TearDown]
    public void TearDown()
    {
        RenderPipeline.Clear();
    }

    [Test]
    public void RenderPipelineBuildsUiCommandsForPanelImageAndText()
    {
        var entity = UiSystem.CreateEntity("""
            <panel id="hud" class="window">
                <text id="title">Inventory</text>
                <image id="icon" src="ui/icon.png" />
            </panel>
            """, """
            .window {
                width: 320px;
                height: 120px;
                padding: 12px;
                gap: 6px;
                background-color: #102030;
            }

            #title {
                height: 32px;
                font-family: TestFont;
                font-size: 24px;
                color: #ffffff;
            }

            #icon {
                width: 32px;
                height: 32px;
            }
            """);

        var capture = new CaptureUiCommandRenderer();
        var render = entity.GetComponent<UiRenderComponent>()!;
        render.Renderer = capture;

        var renderSystem = new UiRenderSystem();
        renderSystem.OnStart(entity);

        var viewport = new Viewport(new FBox3(0, 0, -1, 800, 600, 1), CameraProjections.Orthographic)
        {
            ViewRect = new IVector2(800, 600)
        };

        RenderPipeline.Render(viewport, 1f / 60f);

        Assert.That(capture.Commands.OfType<UiDrawRectCommand>(), Has.Exactly(1).Items);
        Assert.That(capture.Commands.OfType<UiDrawTextCommand>().Single().Text, Is.EqualTo("Inventory"));
        Assert.That(capture.Commands.OfType<UiDrawImageCommand>().Single().Source, Is.EqualTo("ui/icon.png"));

        var panel = capture.Commands.OfType<UiDrawRectCommand>().Single();
        Assert.That(panel.Rect.Width, Is.EqualTo(320));
        Assert.That(panel.Rect.Height, Is.EqualTo(120));

        var text = capture.Commands.OfType<UiDrawTextCommand>().Single();
        Assert.That(text.Rect.X, Is.EqualTo(12));
        Assert.That(text.Rect.Y, Is.EqualTo(12));
        Assert.That(text.FontFamily, Is.EqualTo("TestFont"));
        Assert.That(text.FontSize, Is.EqualTo(24));
    }

    private sealed class CaptureUiCommandRenderer : IUiCommandRenderer
    {
        public IReadOnlyList<IUiRenderCommand> Commands { get; private set; } = [];

        public RenderPassContext Context { get; private set; }

        public UiRenderComponent? Component { get; private set; }

        public void Render(IReadOnlyList<IUiRenderCommand> commands, RenderPassContext context, UiRenderComponent component)
        {
            Commands = commands.ToArray();
            Context = context;
            Component = component;
        }
    }
}
