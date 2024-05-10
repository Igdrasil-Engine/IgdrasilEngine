using System.Reflection;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Components;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Systems;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;
using SFML.Graphics;
using SFML.System;
using Transform = IgdrasilEngine.Engine.Objects.Components.Transform;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Variants;

public abstract class SelectorInspector : InspectorField
{
    public override Collection Generate(object obj, FieldInfo field, Transform parent, float position, float width, bool editable)
    {
        var collection = new Collection(false);
        
        var name = field.Name;
        name = name[..1].ToUpper() + name[1..];
        
        var label = new Entity();
        label.AddComponent(new TextRenderData
        {
            Font = FontBuffer.Get(Properties.Get<string>("StandardFont")!),
            Text = name,
            Size = 16,
            ZIndex = 1000,
            BlendMode = BlendMode.Alpha
        });
        label.AddComponent(new Transform(label, parent)
        {
            Position = new Vector2f()
        });
        collection.Entities.Add(label);
        
        if (editable)
        {
            
        }
        else
        {
            // var data = new Entity();
            // data.AddComponent(new InspectorFieldContainer(obj, field));
            // data.AddComponent(new TextRenderData
            // {
            //     Font = FontBuffer.Get(Properties.Get<string>("StandardFont")!),
            //     Text = field.GetValue(obj)!.ToString() ?? "",
            //     Size = 16,
            //     ZIndex = 1000,
            //     RenderStates = new RenderStates
            //     {
            //         BlendMode = BlendMode.Alpha,
            //         Transform = SFML.Graphics.Transform.Identity
            //     }
            // });
            // data.AddComponent(new Transform(data, parent)
            // {
            //     Position = new Vector2f()
            // });
            // collection.Entities.Add(data);
            //
            // collection.Systems.Add(new TextInspectorReader());
        }
        return collection;
    }

    public override float Size(bool editable)
    {
        throw new NotImplementedException();
    }

    public abstract void Decorate(Collection root, Transform buttonTransform);
}