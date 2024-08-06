
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Game.Render.Systems;

public class Camera : Engine.ECS.System
{

    public Camera(bool parallelUpdate = false) : base(false, false, parallelUpdate)
    {
    }

    public override void Start(Entity entity)
    {
        SceneManager.Current?.Cameras.Add(entity);
    }

    public override void End(Entity entity)
    {
        SceneManager.Current?.Cameras.Remove(entity);
    }
}