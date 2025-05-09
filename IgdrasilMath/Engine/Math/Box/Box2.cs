using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Box;

[StructLayout(LayoutKind.Sequential)]
public struct Box2
{
    [SerializableField, ShowInInspector] public Vector2 Min;
    [SerializableField, ShowInInspector] public Vector2 Max;

    public Vector2 Center => (Min + Max) * 0.5f;
    public Vector2 Size => Max - Min;
    public Vector2 HalfSize => Size * 0.5f;

    public Box2(
        float minX, float minY, 
        float maxX, float maxY)
    {
        Min = new Vector2(minX, minY);
        Max = new Vector2(maxX, maxY);
    }
    public Box2(Vector2 min, Vector2 max)
    {
        Min = min;
        Max = max;
    }
    public Box2(Box2 original) : this(original.Min, original.Max) { }
    
     public static Box2 Union(Box2 a, Box2 b)
    {
        return new Box2(
            Vector2.ComponentMin(a.Min, b.Min),
            Vector2.ComponentMax(a.Max, b.Max)
        );
    }
    
    public static Box2 Intersection(Box2 a, Box2 b)
    {
        return new Box2(
            Vector2.ComponentMax(a.Min, b.Min),
            Vector2.ComponentMin(a.Max, b.Max)
        );
    }
    
    public static bool SphereIntersection(Box2 box, Vector2 origin, float radius)
    {
        var closest = new Vector2(
            MathF.Max(box.Min.X, MathF.Min(origin.X, box.Max.X)),
            MathF.Max(box.Min.Y, MathF.Min(origin.Y, box.Max.Y))
        );
        return Vector2.DistanceSquared(origin, closest) < radius * radius;
    }

    public static float Distance(Box2 box, Vector2 point)
    {
        var dx = MathF.Max(MathF.Abs(point.X - box.Center.X) - box.HalfSize.X, 0);
        var dy =  MathF.Max(MathF.Abs(point.Y - box.Center.Y) - box.HalfSize.Y, 0);
        return MathF.Sqrt(dx * dx + dy * dy);
    }
    
    public static float Distance(Box2 a, Box2 b)
    {
        var u = Vector2.ComponentMax(Vector2.Zero, a.Min - b.Max);
        var v = Vector2.ComponentMax(Vector2.Zero, b.Min - a.Max);
        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }

    public bool ContainsInclusive(Vector2 point)
    {
        return point.X >= Min.X && point.X <= Max.X
               && point.Y >= Min.Y && point.Y <= Max.Y;
    }

    public bool ContainsExclusive(Vector2 point)
    {
        return point.X > Min.X && point.X < Max.X 
               && point.Y > Min.Y && point.Y < Max.Y;
    }
    
    public bool ContainsInclusive(Box2 aabb)
    {
        return ContainsInclusive(aabb.Min) && ContainsInclusive(aabb.Max);
    }
    public bool Collides(Box2 aabb)
    {
        return ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
    }

    public bool ContainsExclusive(Box2 aabb)
    {
        return ContainsExclusive(aabb.Min) && ContainsExclusive(aabb.Max);
    }
    public override string ToString()
    {
        return $"[{Min}, {Max}]";
    }
}