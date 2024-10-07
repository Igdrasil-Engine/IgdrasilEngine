using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Camera : Engine.ECS.System
{

    public override void Start(Entity entity)
    {
        var camera = entity.GetFirstComponent<CameraState>();
        if (camera == null) return;
        camera.Viewport?.Start();
            
        SceneManager.Current?.Cameras.Add(entity);
    }

    public override void End(Entity entity)
    {
        var camera = entity.GetFirstComponent<CameraState>();
        if (camera == null) return;
        camera.Viewport?.Stop();
        
        SceneManager.Current?.Cameras.Remove(entity);
    }
}