using IgdrasilEngine.Engine.Render.UI.Documents;

namespace IgdrasilEngine.Engine.Render.UI.Scripting;

public sealed class UiScriptEvent
{
    public string Name { get; init; } = string.Empty;
    public Element Target { get; init; } = null!;
    public Element CurrentTarget { get; init; } = null!;
    public float X { get; init; }
    public float Y { get; init; }
    public int Button { get; init; }
    public bool Handled { get; set; }
}
