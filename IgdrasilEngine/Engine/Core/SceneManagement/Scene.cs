using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    private readonly PriorityQueue<RenderTask, DrawableData> _tasks = new();
    public readonly BVH2D<Transform> Bvh2D = new();
    
    public new void Render(RenderContext context)
    {
        // Render task planner is slow process
        // Maybe in future need replaced to updatable sorted tree
        AddRenderTasks(_tasks);
        while (_tasks.TryDequeue(out var task, out _))
            task.System.Render(task.Entity, context);
    }

}