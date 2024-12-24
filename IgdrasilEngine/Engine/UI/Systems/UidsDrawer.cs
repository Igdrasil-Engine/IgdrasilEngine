using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.UI.Components;
using Button = IgdrasilEngine.Engine.UI.Components.Button;

namespace IgdrasilEngine.Engine.UI.Systems;

public class UidsDrawer : ECS.System
{
    public override void OnStart(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var uids = entity.GetFirstComponent<DocumentDrawer>();
        if (uids == null) return;
        if (transform == null) return;
        
        // TODO: Complete document system 
        
    }

    public override void OnEnd(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        
    }
}