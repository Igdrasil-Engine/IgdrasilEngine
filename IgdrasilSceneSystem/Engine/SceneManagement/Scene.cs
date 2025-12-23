using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    internal readonly List<Entity> CameraBuffer = [];
    internal readonly RectBVH3D<Transform> TransformBuffer = new();
    public IReadOnlyCollection<Entity> Cameras => CameraBuffer;
    public Entity? ScreenCamera => Cameras.LastOrDefault(entity => entity.GetComponents<Camera>().Any(state => state.Texture == null), null);

    public IReadOnlyRectBVH3D<Transform> Transforms => TransformBuffer;
    private readonly Queue<(Entity, Renderer, RenderData)> _defaultRenderQueue = new();
    private readonly PriorityQueue<(Entity, Renderer, RenderData), float> _transparencyRenderQueue = new();

    private Scene() {}

    public Scene(bool executeParentSystems = false) : base(executeParentSystems) { }

    public void Render(Viewport viewport, float delta)
    {
        LoadRenderQueue(transform => {
            var vec = viewport.WorldToView(transform.ToMatrix()) * FVector4.Ana;
            return -vec.Z / vec.W;
        }, _defaultRenderQueue, _transparencyRenderQueue);
        TaskManager.RenderUpdate();
        // First render opaque objects
        while (_defaultRenderQueue.Count > 0)
        {
            var (entity, system, data) = _defaultRenderQueue.Dequeue();
            system.OnRender(entity, data, viewport, delta);
        }
        // Then render transparent objects
        while (_transparencyRenderQueue.Count > 0)
        {
            var (entity, system, data) = _transparencyRenderQueue.Dequeue();
            system.OnRender(entity, data, viewport, delta);
        }
    }
}