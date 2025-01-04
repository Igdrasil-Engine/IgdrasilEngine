using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.UI.Components;
using Button = IgdrasilEngine.Engine.UI.Components.Button;

namespace IgdrasilEngine.Engine.UI.Systems;

public class UidsDrawer : ECS.System
{
    public override void OnStart(Entity entity)
    {
        var transform = entity.GetComponent<Transform>();
        var uids = entity.GetComponent<DocumentDrawer>();
        if (uids == null) return;
        if (transform == null) return;
        
        // TODO: Complete document system 
        
    }

    public override void OnEnd(Entity entity)
    {
        var transform = entity.GetComponent<Transform>();
        var button = entity.GetComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        
    }
}