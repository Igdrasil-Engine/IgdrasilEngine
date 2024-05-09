using System.ComponentModel;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Components;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Components.UI;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Systems;

public class TextInspectorReader : Engine.ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var container = entity.GetFirstComponent<InspectorFieldContainer>();
        if (container == null) return;
        var data = entity.GetFirstComponent<TextRenderData>();
        if (data == null) return;
        var field = entity.GetFirstComponent<TextField>();
        if (field == null) return;

        var converter = TypeDescriptor.GetConverter(container.Info.FieldType);
        if (field.Edit)
        {
            var value = converter.ConvertFromString(data.Text);
            container.Info.SetValue(container.Object, value);
        }
        else data.Text = converter.ConvertToString(container.Object) ?? "";
    }
}