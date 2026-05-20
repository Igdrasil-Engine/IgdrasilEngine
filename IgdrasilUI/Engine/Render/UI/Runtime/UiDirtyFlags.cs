namespace IgdrasilEngine.Engine.Render.UI.Runtime;

[Flags]
public enum UiDirtyFlags
{
    None = 0,
    Structure = 1,
    Style = 2,
    Layout = 4,
    Paint = 8,
    HitTest = 16,
    All = Structure | Style | Layout | Paint | HitTest
}
