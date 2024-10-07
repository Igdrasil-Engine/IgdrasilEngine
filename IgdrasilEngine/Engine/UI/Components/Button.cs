using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.UI.Components;

public class Button : Component
{
    public override Entity? Entity { get; internal set; }
    public Event<Vector2I> Invoker;
    public event Action? OnClick;

    public Button(Event<Vector2I> invoker)
    {
        Invoker = invoker;
    }

    public void Click()
    {
        OnClick?.Invoke();
    }
}