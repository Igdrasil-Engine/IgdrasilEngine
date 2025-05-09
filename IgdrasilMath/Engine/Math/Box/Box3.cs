
using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Box;

[StructLayout(LayoutKind.Sequential)]
public struct Box3
{
    [SerializableField, ShowInInspector] public Vector3 Min;
    [SerializableField, ShowInInspector] public Vector3 Max;

    public Vector3 Center => (Min + Max) * 0.5f;
    public Vector3 Size => Max - Min;
    public Vector3 HalfSize => Size * 0.5f;
    
    public Box3(Vector3 min, Vector3 max)
    {
        Min = min;
        Max = max;
    }
    
    public Box3(
        float minX, float minY, float minZ, 
        float maxX, float maxY, float maxZ)
    {
        Min = new Vector3(minX, minY, minZ);
        Max = new Vector3(maxX, maxY, maxZ);
    }
    public Box3(Box3 original) : this(original.Min, original.Max) { }
    
    public static Box3 Union(Box3 a, Box3 b)
    {
        return new Box3(
            Vector3.ComponentMin(a.Min, b.Min),
            Vector3.ComponentMax(a.Max, b.Max)
        );
    }
    public static Box3 Intersection(Box3 a, Box3 b)
    {
        return new Box3(
            Vector3.ComponentMax(a.Min, b.Min),
            Vector3.ComponentMin(a.Max, b.Max)
        );
    }
    public static bool SphereIntersection(Box3 box, Vector3 origin, float radius)
    {
        var closest = new Vector3(
            MathF.Max(box.Min.X, MathF.Min(origin.X, box.Max.X)),
            MathF.Max(box.Min.Y, MathF.Min(origin.Y, box.Max.Y)),
            MathF.Max(box.Min.Z, MathF.Min(origin.Z, box.Max.Z))
        );
        return Vector3.DistanceSquared(origin, closest) < radius * radius;
    } 
    public static float Distance(Box3 box, Vector3 point)
    {
        var dx = MathF.Max(MathF.Abs(point.X - box.Center.X) - box.HalfSize.X, 0);
        var dy =  MathF.Max(MathF.Abs(point.Y - box.Center.Y) - box.HalfSize.Y, 0);
        var dz =  MathF.Max(MathF.Abs(point.Z - box.Center.Z) - box.HalfSize.Z, 0);
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }
    public static float Distance(Box3 a, Box3 b)
    {
        var u = Vector3.ComponentMax(Vector3.Zero, a.Min - b.Max);
        var v = Vector3.ComponentMax(Vector3.Zero, b.Min - a.Max);
        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }

    public bool ContainsInclusive(Vector3 point)
    {
        return point.X >= Min.X && point.X <= Max.X
               && point.Y >= Min.Y && point.Y <= Max.Y 
               && point.Z >= Min.Z && point.Z <= Max.Z;
    }

    public bool ContainsExclusive(Vector3 point)
    {
        return point.X > Min.X && point.X < Max.X 
               && point.Y > Min.Y && point.Y < Max.Y 
               && point.Z > Min.Z && point.Z < Max.Z;
    }
    public bool ContainsInclusive(Box3 point)
    {
        return ContainsInclusive(point.Min) && ContainsInclusive(point.Max);
    }

    public bool ContainsExclusive(Box3 point)
    {
        return ContainsExclusive(point.Min) && ContainsExclusive(point.Max);
    }
    
    public override string ToString()
    {
        return $"[{Min}, {Max}]";
    }

    public bool Collides(Box3 aabb)
    {
        return ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
    }
}