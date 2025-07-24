namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem;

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

    protected bool Equals(ShiftBox other)
    {
        return Left.Equals(other.Left) && Right.Equals(other.Right) && Top.Equals(other.Top) && Bottom.Equals(other.Bottom);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ShiftBox)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Left, Right, Top, Bottom);
    }
}