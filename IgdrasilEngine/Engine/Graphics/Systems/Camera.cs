using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Graphics.Systems;

public class Camera : Engine.ECS.System
{

    public override void Start(Entity entity)
    {
        SceneManager.Current?.Cameras.Add(entity);
    }

    public override void End(Entity entity)
    {
        SceneManager.Current?.Cameras.Remove(entity);
    }
}