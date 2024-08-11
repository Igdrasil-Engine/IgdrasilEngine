using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Game.Components;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    public List<Entity> Cameras { get; } = new();
    
    
    public readonly BVH2D<Transform> Bvh2D = new();
    private readonly PriorityQueue<(Entity, ECS.System), float> _renderOrder = new();

    public void Render(Viewport viewport, float delta)
    {
        Render(_renderOrder);
        while (_renderOrder.Count > 0)
        {
            var (entity, system) = _renderOrder.Dequeue();
            system.Render(entity, viewport, delta);
        }
    }
}