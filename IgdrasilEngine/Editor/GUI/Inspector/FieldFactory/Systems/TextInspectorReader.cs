using System.ComponentModel;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Components;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.UI.Components;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Systems;

public class TextInspectorReader : Engine.ECS.System
{
    // public override void Update(Entity entity, float deltaTime)
    // {
    //     var container = entity.GetFirstComponent<InspectorFieldContainer>();
    //     if (container == null) return;
    //     var data = entity.GetFirstComponent<TextRenderData>();
    //     if (data == null) return;
    //     var field = entity.GetFirstComponent<TextField>();
    //     if (field == null) return;
    //
    //     var converter = TypeDescriptor.GetConverter(container.Info.FieldType);
    //     if (field.Edit)
    //     {
    //         var value = converter.ConvertFromString(field.Text);
    //         container.Info.SetValue(container.Object, value);
    //     }
    //     else field.Text = converter.ConvertToString(container.Object) ?? "";
    // }
}