namespace IgdrasilEngine.Engine.Render.UI.Events;

[Flags]
public enum UiElementState
{
    None = 0,
    Hover = 1,
    Active = 2,
    Focus = 4,
    Disabled = 8
}
