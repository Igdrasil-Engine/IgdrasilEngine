using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Components;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Systems;

public class TextInspectorWriter : Engine.ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var container = entity.GetFirstComponent<InspectorFieldContainer>();
        if (container == null) return;
        var data = entity.GetFirstComponent<TextRenderData>();
        if (data == null) return;
        data.Text = container.Info.GetValue(container.Object)!.ToString() ?? "";
    }
}