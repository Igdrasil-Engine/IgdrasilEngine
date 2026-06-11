using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed class UiRenderPass(UiDocumentComponent document, UiRenderComponent render) : IRenderPass
{
    private readonly UiRenderTreeBuilder _builder = new();

    public bool IsEnabled => render.IsEnabled;

    public int RenderOrder => render.RenderOrder;

    public void Render(RenderPassContext context)
    {
        var runtime = document.EnsureRuntime();
        if (render.AutoUpdate || document.AutoUpdate)
            runtime.Update();

        var canvasSize = render.ResolveCanvasSize(context.Viewport);
        var commands = _builder.Build(runtime, canvasSize.X, canvasSize.Y, render.PixelSnap);
        render.Renderer.Render(commands, context, render);
    }
}
