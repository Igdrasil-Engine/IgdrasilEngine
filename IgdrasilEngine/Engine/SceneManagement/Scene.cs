using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Game.Components;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    public List<Entity> Cameras { get; } = new();
    
    
    public readonly BVH2D<Transform> Bvh2D = new();
    // public void Render(CommandList commandList)
    // {
    //     throw new NotImplementedException();
    // }
}