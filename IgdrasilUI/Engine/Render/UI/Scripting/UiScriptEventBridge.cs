using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Events;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Render.UI.Scripting;

public sealed class UiScriptEventBridge<TResult, TInterface>
    where TInterface : IModuleInterface
{
    private readonly IScriptEngine<TResult, TInterface> _engine;

    public UiScriptEventBridge(IScriptEngine<TResult, TInterface> engine)
    {
        _engine = engine;
    }

    public void Bind(Element element, string eventName, string script)
    {
        ArgumentNullException.ThrowIfNull(element);

        switch (NormalizeEventName(eventName))
        {
            case "click":
                element.OnClick += (_, e) => Execute("click", element, e, script);
                break;
            case "pointerenter":
            case "mouseenter":
                element.OnPointerEnter += (_, e) => Execute("pointerenter", element, e, script);
                break;
            case "pointerleave":
            case "mouseleave":
                element.OnPointerLeave += (_, e) => Execute("pointerleave", element, e, script);
                break;
            case "pointermove":
            case "mousemove":
                element.OnPointerMove += (_, e) => Execute("pointermove", element, e, script);
                break;
            case "pointerdown":
            case "mousedown":
                element.OnPointerDown += (_, e) => Execute("pointerdown", element, e, script);
                break;
            case "pointerup":
            case "mouseup":
                element.OnPointerUp += (_, e) => Execute("pointerup", element, e, script);
                break;
            default:
                throw new ArgumentException($"Unsupported UI event: {eventName}", nameof(eventName));
        }
    }

    public void BindClick(Element element, string script) => Bind(element, "click", script);

    private void Execute(string eventName, Element currentTarget, UiPointerEvent pointerEvent, string script)
    {
        var previousEvent = _engine.GetValue<UiScriptEvent>("event");
        var previousTarget = _engine.GetValue<Element>("self");

        var scriptEvent = new UiScriptEvent
        {
            Name = eventName,
            Target = pointerEvent.Target,
            CurrentTarget = currentTarget,
            X = pointerEvent.X,
            Y = pointerEvent.Y,
            Button = pointerEvent.Button,
            Handled = pointerEvent.Handled
        };

        _engine.SetValue("event", scriptEvent);
        _engine.SetValue("self", currentTarget);
        try
        {
            _engine.Execute(script);
            pointerEvent.Handled = scriptEvent.Handled;
        }
        finally
        {
            _engine.SetValue("event", previousEvent);
            _engine.SetValue("self", previousTarget);
        }
    }

    private static string NormalizeEventName(string eventName) =>
        eventName.Replace("-", string.Empty).Replace("_", string.Empty).Trim().ToLowerInvariant();
}
