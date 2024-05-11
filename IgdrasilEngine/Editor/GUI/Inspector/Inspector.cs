using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render.Components;

namespace IgdrasilEngine.Editor.GUI.Inspector;

public class Inspector : Engine.ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var data = entity.GetFirstComponent<InspectorData>();
        if (data is not { Updated: true }) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var drawable = entity.GetFirstComponent<DrawableData>();
        if (drawable == null) return;

        var size = drawable.GetDrawableSize();
        data.InspectorRoot.Collections.Clear();
        
        if (data.InspectorFields == null) return;
        
        float position = 0;
        foreach (var field in data.InspectorFields)
        {
            var val = field.GetValue(data.Object)!;
            var factory = InspectorFactory.Get(val);
            if (factory == null) continue;
            
            var editable = Attribute.IsDefined(field, typeof(EditInInspectorAttribute));
            data.InspectorRoot.Collections.Add(Guid.NewGuid().ToString(), 
                factory.Generate(data.Object, field, transform, position, size.Size.X, editable));
            position += factory.Size(editable) + data.LenBetweenFields;
                
            var spaceAttribute = field.GetCustomAttribute<SpaceAttribute>();
            if (spaceAttribute == null) continue;
            position += spaceAttribute.Size * data.SpaceLen;
        }

        data.Updated = false;
    }
}