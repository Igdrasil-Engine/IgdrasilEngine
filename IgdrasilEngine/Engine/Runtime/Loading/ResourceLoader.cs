using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Engine.Runtime.Loading;

public class ResourceLoader<T> : ECS.System
{
    public override void OnStart(Entity entity)
    {
        if (!entity.TryGetComponent<ResourceLoaderData<T>>(out var data)) return;
        
        if (Igdrasil.Resources[data.ResourcePath] is T resource) 
            data.OnLoad.Invoke(resource);
        
        if (data.DestroyAfterLoad) 
            entity.RemoveComponent(data);
    }
}