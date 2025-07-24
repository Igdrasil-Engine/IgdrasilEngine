using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Render.UI_Old.Components;

public class Button : Component
{
    public override Entity? Entity { get; protected set; }
    
    [SerializableField, ShowInInspector] 
    public string ActionName { get; set; } = "Button Click";
    [SerializableField, ShowInInspector] 
    public GameEvent OnClick { get; private set; } = new();

    public void Click() => OnClick.Invoke();
}