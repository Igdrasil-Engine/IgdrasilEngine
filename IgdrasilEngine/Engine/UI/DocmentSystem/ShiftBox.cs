using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace IgdrasilEngine.Engine.UI.DocmentSystem;

public class ShiftBox(float left, float right, float top, float bottom)
{
    public ShiftBox() : this(0) {}
    public ShiftBox(float all) : this(all, all) {}
    public ShiftBox(float lr, float tb) : this(lr, lr, tb, tb) {}
    
    public float Left { get; set; } = left;
    public float Right { get; set; } = right;
    public float Top { get; set; } = top;
    public float Bottom { get; set; } = bottom;

    public override string ToString() => $"({Left}, {Right}, {Top}, {Bottom})";
}