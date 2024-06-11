using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;

namespace IgdrasilEngine.Engine.UI.Components;

public class Button : Component
{
    [SerializableField] [EditInInspector] public readonly GameEvent OnClick = new();
    public override Content Serialize(Container container)
    {
        return new Content(GetType(), GUID);
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}