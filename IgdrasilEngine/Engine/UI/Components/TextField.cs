using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;

namespace IgdrasilEngine.Engine.UI.Components;

public class TextField : Component
{
    [EditInInspector] public string Text = "";
    internal float Time = 0;
    internal bool Edit = false;
    [EditInInspector] public readonly GameEvent OnEditStart = new();
    [EditInInspector] public readonly GameEvent<string> OnTextEdited = new();
    [EditInInspector] public readonly GameEvent OnEditEnd = new();
}