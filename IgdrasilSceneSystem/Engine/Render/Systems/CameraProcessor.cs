using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Render.Systems;

/// <summary>
/// Система обработки камер в сцене
/// </summary>
public class CameraProcessor : Engine.ECS.System
{
    /// <summary>
    /// Вызывается при старте обработки сущности
    /// </summary>
    /// <param name="entity">Сущность, для которой начинается обработка</param>
    public override void OnStart(Entity entity)
    {
        foreach (var camera in entity.GetComponents<Camera>())
            camera.Viewport?.Start();
        SceneManager.Current?.CameraBuffer.Add(entity);
    }
    /// <summary>
    /// Вызывается при завершении обработки сущности
    /// </summary>
    /// <param name="entity">Сущность, для которой завершается обработка</param>
    public override void OnEnd(Entity entity)
    {
        foreach (var camera in entity.GetComponents<Camera>())
            camera.Viewport?.Stop();
        SceneManager.Current?.CameraBuffer.Remove(entity);
    }
}