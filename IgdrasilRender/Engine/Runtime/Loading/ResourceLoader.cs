using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Runtime.Loading;

public class ResourceLoader<T> : ECS.System
{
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