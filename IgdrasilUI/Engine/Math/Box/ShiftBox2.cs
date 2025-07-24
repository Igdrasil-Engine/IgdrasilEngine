namespace IgdrasilEngine.Engine.Math.Box;

public struct ShiftBox2(float left, float right, float top, float bottom)
{
    public ShiftBox2() : this(0) {}
    public ShiftBox2(float all) : this(all, all) {}
    public ShiftBox2(float lr, float tb) : this(lr, lr, tb, tb) {}
    
    public float Left { get; set; } = left;
    public float Right { get; set; } = right;
    public float Top { get; set; } = top;
    public float Bottom { get; set; } = bottom;

    public override string ToString() => $"[{Left}, {Right}, {Top}, {Bottom}]";

    public bool Equals(ShiftBox2 other) => 
        Left.Equals(other.Left) && Right.Equals(other.Right) && Top.Equals(other.Top) && Bottom.Equals(other.Bottom);

    public override bool Equals(object? obj) => 
        obj is not null && obj.GetType() == GetType() && Equals((ShiftBox2)obj);

    public override int GetHashCode() => HashCode.Combine(Left, Right, Top, Bottom);
}