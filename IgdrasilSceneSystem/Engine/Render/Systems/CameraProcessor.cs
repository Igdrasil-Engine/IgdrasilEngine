using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Render.Systems;

public class CameraProcessor : Engine.ECS.System
{

    public override void OnStart(Entity entity)
    {
        foreach (var camera in entity.GetComponents<Camera>())
            camera.Viewport?.Start();
        SceneManager.Current?.CameraBuffer.Add(entity);
    }

    public override void OnEnd(Entity entity)
    {
        foreach (var camera in entity.GetComponents<Camera>())
            camera.Viewport?.Stop();
        SceneManager.Current?.CameraBuffer.Remove(entity);
    }
}