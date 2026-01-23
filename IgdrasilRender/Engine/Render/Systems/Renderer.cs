using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Renderer : Engine.ECS.System
{
    public override void OnStart(Entity entity)
    {
        var renderers = entity.GetComponents<RenderData>().ToArray();
        if (renderers.Length == 0) return;
        TaskManager.AddRenderTask(new SimpleTask(CreateDrawables, () => true, () => false, false)
        {
            Name = $"Renderer.CreateDrawables ({entity.Name ?? "unnamed"})",
            Category = TaskCategory.Render,
            Priority = TaskPriority.High
        });
        return;
        void CreateDrawables()
        {
            foreach (var renderer in renderers)
            {
                renderer.GetDrawable()?.Create();
                foreach (var material in renderer.Materials)
                    material?.InitializeFromShader();
            }
        }
    }

    public void OnRender(Entity entity, RenderData data, Viewport viewport, float delta)
    {
        var transform = entity.GetComponent<Transform>();
        if (transform == null) return;
        var drawable = data.GetDrawable();
        if (drawable == null) return;

        viewport.Draw(drawable, new RenderState(transform.ToMatrix(), data.Materials));
        transform.BoundaryBox = data.GetDrawableSize();
    }

    public override void OnEnd(Entity entity)
    {
        var renderers = entity.GetComponents<RenderData>().ToArray();
        if (renderers.Length == 0) return;
        TaskManager.AddRenderTask(new SimpleTask(DisposeDrawables, () => true, () => false, false)
        {
            Name = $"Renderer.DisposeDrawables ({entity.Name ?? "unnamed"})",
            Category = TaskCategory.Render,
            Priority = TaskPriority.High
        });
        return;
        void DisposeDrawables()
        {
            foreach (var renderer in renderers)
                renderer.GetDrawable()?.Dispose();
        }
    }
}