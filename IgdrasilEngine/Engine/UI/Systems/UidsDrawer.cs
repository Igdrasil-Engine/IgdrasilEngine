using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.UI.Components;
using Button = IgdrasilEngine.Engine.UI.Components.Button;

namespace IgdrasilEngine.Engine.UI.Systems;

public class UidsDrawer : ECS.System
{
    public override void Start(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var uids = entity.GetFirstComponent<UidsContent>();
        if (uids == null) return;
        if (transform == null) return;
        
        // TODO: Complete document system 
        
    }

    public override void End(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        
    }
}