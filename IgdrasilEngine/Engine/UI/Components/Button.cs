using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.UI.Components;

public class Button : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField, ShowInInspector] public GameEvent<Vector2I> Invoker { get; private set; } = new();
    [SerializableField, ShowInInspector] public GameEvent OnClick { get; private set; } = new();

    public void Click() => OnClick.Invoke();
}