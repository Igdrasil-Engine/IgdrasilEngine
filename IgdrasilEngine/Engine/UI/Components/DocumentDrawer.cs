using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.UI.DocmentSystem;
using IgdrasilEngine.Engine.UI.DocmentSystem.Style;

namespace IgdrasilEngine.Engine.UI.Components;

public class DocumentDrawer : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] public UIDocument? Document { get; set; }
    [SerializableField] public StyleSheet? StyleSheet { get; set; }
}