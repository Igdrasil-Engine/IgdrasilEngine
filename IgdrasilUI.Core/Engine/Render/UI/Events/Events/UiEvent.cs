using IgdrasilEngine.Engine.Render.UI.Documents;

namespace IgdrasilEngine.Engine.Render.UI.Events;

public abstract class UiEvent(Element target)
{
    public Element Target { get; } = target;
    public Element CurrentTarget { get; internal set; } = target;
    public bool Handled { get; set; }
}
