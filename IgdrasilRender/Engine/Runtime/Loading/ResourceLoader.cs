using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Runtime.Loading;

/// <summary>
/// Система загрузки ресурсов через ECS
/// </summary>
/// <typeparam name="T">Тип ресурса</typeparam>
public class ResourceLoader<T> : ECS.System
{
    /// <summary>
    /// Вызывается при старте сущности с компонентом ResourceLoaderData&lt;T&gt;
    /// </summary>
    /// <param name="entity">Сущность, для которой вызывается метод</param>
    public override void OnStart(Entity entity)
    {
        if (!entity.TryGetComponent<ResourceLoaderData<T>>(out var data)) return;
        Igdrasil.AssetManager.RequestAsset<T>(
            data.ResourcePath,
            resource =>
            {
                data.OnLoad.Invoke(resource);
                if (data.DestroyAfterLoad)
                    entity.RemoveComponent(data);
            }
        );
    }
}