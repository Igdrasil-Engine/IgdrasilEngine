using IgdrasilEngine.Engine.Render.UI.Documents;

namespace IgdrasilEngine.Engine.Render.UI.Events;

public sealed class UiPointerEvent(Element target, float x, float y, int button = 0) : UiEvent(target)
{
    public float X { get; } = x;
    public float Y { get; } = y;
    public int Button { get; } = button;
}
