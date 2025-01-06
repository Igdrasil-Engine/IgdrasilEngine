using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Camera : Engine.ECS.System
{

    public override void OnStart(Entity entity)
    {
        foreach (var camera in entity.GetComponents<CameraState>())
            camera.Viewport?.Start();
        SceneManager.Current?.Cameras.Add(entity);
    }

    public override void OnEnd(Entity entity)
    {
        foreach (var camera in entity.GetComponents<CameraState>())
            camera.Viewport?.Stop();
        SceneManager.Current?.Cameras.Remove(entity);
    }
}