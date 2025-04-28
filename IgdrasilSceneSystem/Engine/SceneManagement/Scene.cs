using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Matrices;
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
    private readonly PriorityQueue<(Entity, Renderer, RenderData), float> _renderQueue = new();

    private Scene() {}

    public Scene(bool executeParentSystems = false) : base(executeParentSystems) { }

    public void Render(Viewport viewport, float delta)
    {
        LoadRenderQueue(transform =>
        {
            var vec = viewport.WorldToView(transform.ToMatrix()) * Vector4.Ana;
            return -vec.Z / vec.W;
        }, _renderQueue);
        TaskManager.RenderUpdate();
        while (_renderQueue.Count > 0)
        {
            var (entity, system, data) = _renderQueue.Dequeue();
            system.OnRender(entity, data, viewport, delta);
        }
    }
}