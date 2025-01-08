using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    public List<Entity> Cameras { get; } = [];
    public Entity? ScreenCamera => Cameras.LastOrDefault(entity => entity.GetComponents<CameraState>().Any(state => state.Texture == null), null);


    public readonly RectBVH2D<Transform> Transforms = new();
    private readonly PriorityQueue<(Entity, ECS.System, RenderData), float> _renderOrder = new();

    private Scene() {}

    public Scene(bool executeParentSystems = false) : base(executeParentSystems) { }

    public void Render(Viewport viewport, float delta)
    {
        Render(_renderOrder);
        TaskManager.RenderUpdate();
        while (_renderOrder.Count > 0)
        {
            var (entity, system, data) = _renderOrder.Dequeue();
            system.OnRender(entity, data, viewport, delta);
        }
    }
}