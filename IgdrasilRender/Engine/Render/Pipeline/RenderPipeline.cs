using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Render.Pipeline;

/// <summary>
/// Global render-pass registry independent from any scene abstraction.
/// </summary>
public static class RenderPipeline
{
    private static readonly List<IRenderPass> Passes = [];
    private static readonly object Sync = new();

    public static IReadOnlyList<IRenderPass> RegisteredPasses
    {
        get
        {
            lock (Sync)
                return Passes.ToArray();
        }
    }

    public static void Register(IRenderPass pass)
    {
        ArgumentNullException.ThrowIfNull(pass);
        lock (Sync)
        {
            if (Passes.Contains(pass)) return;
            Passes.Add(pass);
        }
    }

    public static void Unregister(IRenderPass pass)
    {
        lock (Sync)
            Passes.Remove(pass);
    }

    public static void Clear()
    {
        lock (Sync)
            Passes.Clear();
    }

    public static void Render(Viewport viewport, float deltaTime)
    {
        IRenderPass[] passes;
        lock (Sync)
            passes = Passes
                .Where(pass => pass.IsEnabled)
                .OrderBy(pass => pass.RenderOrder)
                .ToArray();

        var context = new RenderPassContext(viewport, deltaTime);
        foreach (var pass in passes)
            pass.Render(context);
    }
}
