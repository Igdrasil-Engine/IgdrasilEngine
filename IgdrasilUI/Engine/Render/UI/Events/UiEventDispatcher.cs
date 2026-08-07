using IgdrasilEngine.Engine.Render.UI.Documents;

namespace IgdrasilEngine.Engine.Render.UI.Events;

public static class UiEventDispatcher
{
    public static void Bubble(Element target, UiEvent uiEvent, Action<Element, UiEvent> invoke)
    {
        for (var current = target; current != null && !uiEvent.Handled; current = current.Parent)
        {
            uiEvent.CurrentTarget = current;
            invoke(current, uiEvent);
        }
    }
}
