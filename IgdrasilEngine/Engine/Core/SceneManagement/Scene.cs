using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Graphics;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    private readonly PriorityQueue<RenderTask, DrawableData> _tasks = new();
    public new void Render(RenderTarget target)
    {
        // Render task planner is slow process
        // Maybe in future need replaced to updatable sorted tree
        AddRenderTasks(_tasks);
        while (_tasks.TryDequeue(out var task, out _))
            task.System.Render(task.Entity, target);
    }

}