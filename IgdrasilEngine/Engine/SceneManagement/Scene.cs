using IgdrasilEngine.Game.Components;
using Veldrid;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Scene : Collection
{
    public CameraState? Camera { get; set; }
    // public readonly BVH2D<Transform> Bvh2D = new();
    public void Render(CommandList commandList)
    {
        throw new NotImplementedException();
    }
}