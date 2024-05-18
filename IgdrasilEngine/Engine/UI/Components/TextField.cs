using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;

namespace IgdrasilEngine.Engine.UI.Components;

public class TextField : Component
{
    [SerializableField] [EditInInspector] public string Text = "";
    internal float Time = 0;
    internal bool Edit = false;
    [SerializableField] [EditInInspector] public readonly GameEvent OnEditStart = new();
    [SerializableField] [EditInInspector] public readonly GameEvent<string> OnTextEdited = new();
    [SerializableField] [EditInInspector] public readonly GameEvent OnEditEnd = new();
    public override Content Serialize(Container container)
    {
        throw new NotImplementedException();
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}