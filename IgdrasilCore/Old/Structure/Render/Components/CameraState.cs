using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using ECS_Component = IgdrasilEngine.Engine.ECS.Component;

namespace IgdrasilEngine.Engine.Render.Components;

public class CameraState : ECS_Component
{
    
    [SerializableField] [EditInInspector] public RenderContext? Context;

    public override Content Serialize(Container container)
    {
        return new Content(GetType(), GUID);
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}