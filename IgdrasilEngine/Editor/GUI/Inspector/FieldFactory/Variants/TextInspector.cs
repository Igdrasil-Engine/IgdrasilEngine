using System.Reflection;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Components;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Systems;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using SFML.Graphics;
using SFML.System;
using Transform = IgdrasilEngine.Engine.Components.Transform;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Variants;

public class TextInspector : InspectorField
{
    public override Collection Generate(object obj, FieldInfo field, Transform transform, float position, float width, bool editable)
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
            RenderStates = new RenderStates
            {
                BlendMode = BlendMode.Alpha,
                Transform = SFML.Graphics.Transform.Identity
            }
        });
        label.AddComponent(new Transform(label, transform)
        {
            Position = new Vector2f()
        });
        collection.Entities.Add(label);
        
        if (editable)
        {
            
            collection.Systems.Add(new TextInspectorReader());
        }
        else
        {
            var data = new Entity();
            data.AddComponent(new InspectorFieldContainer(obj, field));
            data.AddComponent(new TextRenderData
            {
                Font = FontBuffer.Get(Properties.Get<string>("StandardFont")!),
                Text = field.GetValue(obj)!.ToString() ?? "",
                Size = 16,
                ZIndex = 1000,
                RenderStates = new RenderStates
                {
                    BlendMode = BlendMode.Alpha,
                    Transform = SFML.Graphics.Transform.Identity
                }
            });
            data.AddComponent(new Transform(data, transform)
            {
                Position = new Vector2f()
            });
            collection.Entities.Add(data);
            
            collection.Systems.Add(new TextInspectorWriter());
        }
        return collection;
    }

    public override float Size(bool editable)
    {
        return 0;
    }
}