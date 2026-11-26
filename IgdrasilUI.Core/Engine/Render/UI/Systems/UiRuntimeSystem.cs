using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.Systems;

public class UiRuntimeSystem : IgdrasilEngine.Engine.ECS.System
{
    public override void OnStart(Entity entity)
    {
        entity.GetComponent<UiDocumentComponent>()?.EnsureRuntime();
    }

    public override void OnUpdate(Entity entity, float deltaTime)
    {
        var ui = entity.GetComponent<UiDocumentComponent>();
        if (ui is not { AutoUpdate: true }) return;

        ui.EnsureRuntime().Update();
    }
}
