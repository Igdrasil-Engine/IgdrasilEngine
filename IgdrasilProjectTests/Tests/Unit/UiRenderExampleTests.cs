using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI;
using IgdrasilEngine.Engine.Render.UI.Components;
using IgdrasilEngine.Engine.Render.UI.Systems;
using IgdrasilEngine.Testing.Visual;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class UiRenderExampleTests
{
    [TearDown]
    public void TearDown()
    {
        RenderPipeline.Clear();
    }

    [Test]
    [Apartment(ApartmentState.STA)]
    public void EngineRenderLoopDrawsUiWithIndependentCanvasSize()
    {
        const int windowWidth = 1280;
        const int windowHeight = 720;
        const int canvasWidth = 320;
        const int canvasHeight = 180;

        var iconTexture = TestImages.Checkerboard(
            8,
            8,
            2,
            new FVector4(1, 0, 1, 1),
            new FVector4(0, 1, 1, 1));
        var entity = CreateVisualUiEntity();
        var renderSystem = new UiRenderSystem();

        var frame = EngineVisualTestRunner.RenderPipelineFrame(new EngineVisualTestOptions
        {
            WindowSize = new IVector2(windowWidth, windowHeight),
            Title = "IgdrasilUI Visual Render Test"
        }, () =>
        {
            Igdrasil.LoadTexture("ui/icon.png", iconTexture);

            var render = entity.GetComponent<UiRenderComponent>()!;
            render.CanvasSize = new IVector2(canvasWidth, canvasHeight);
            render.RegisterFont(new Font("TestFont", "Silkscreen-Regular.ttf", 32));
            renderSystem.OnStart(entity);
        });

        EngineVisualAssert.ContainsApproxColor(frame, 0x102030);
        EngineVisualAssert.ContainsApproxColor(frame, 0xff00ff);
        EngineVisualAssert.ContainsApproxColor(frame, 0x00ffff);
    }

    private static Entity CreateVisualUiEntity()
    {
        return UiSystem.CreateEntity("""
            <panel id="hud" class="window">
                <text id="title">UI</text>
                <image id="icon" src="ui/icon.png" />
            </panel>
            """, """
            .window {
                width: 180px;
                height: 140px;
                padding: 12px;
                gap: 6px;
                background-color: #102030;
            }

            #title {
                height: 56px;
                font-family: TestFont;
                font-size: 48px;
                color: #ffffff;
            }

            #icon {
                width: 32px;
                height: 32px;
            }
            """);
    }

}
