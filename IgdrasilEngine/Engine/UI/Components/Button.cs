using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.ECS.Events;
using IgdrasilEngine.Engine.Input.Actions;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.UI.Components;

public class Button : Component
{
    public Event<Vector2I> Invoker;
    public Event OnClick { get; set; } = new();

    public Button() { }
    public Button(Event<Vector2I> invoker)
    {
        Invoker = invoker;
    }
}