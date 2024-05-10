using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;

namespace IgdrasilEngine.Engine.UI.Components;

public class Button : Component
{
    [EditInInspector] public readonly GameEvent OnClick = new();
}