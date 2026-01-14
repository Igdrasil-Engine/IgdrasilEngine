
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Boxes;




/// <summary>
/// Represents a 2D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FBox2
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public FVector2 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public FVector2 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public FVector2 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public FVector2 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public FVector2 HalfSize => Size / 2;

    public FBox2(
        FVector2 min,
        FVector2 max)
    {
        Min = min;
        Max = max;
    }

    public FBox2(
        float min0,
                float min1,
                float max0,
        float max1
        
    )
    {
        Min = new FVector2(
            min0, 
                        min1
                        
        );

        Max = new FVector2(
            max0, 
                        max1
                        
        );
    }

    public FBox2(FBox2 original)
        : this(original.Min, original.Max) { }

    public static FBox2 Union(FBox2 a, FBox2 b)
    {
        return new FBox2(
            FVector2.ComponentMin(a.Min, b.Min),
            FVector2.ComponentMax(a.Max, b.Max)
        );
    }

    public static FBox2 Intersection(FBox2 a, FBox2 b)
    {
        return new FBox2(
            FVector2.ComponentMax(a.Min, b.Min),
            FVector2.ComponentMin(a.Max, b.Max)
        );
    }

    public static bool SphereIntersection(
        FBox2 box,
        FVector2 origin,
        float radius)
    {
        var closest =
            FVector2.ComponentMax(
                box.Min,
                FVector2.ComponentMin(origin, box.Max));

        return
            FVector2.DistanceSquared(origin, closest)
            < radius * radius;
    }

    public static float Distance(
        FBox2 box,
        FVector2 point) =>
        FVector2.ComponentMax(
            FVector2.Abs(point - box.Center) - box.HalfSize,
            FVector2.Zero
        ).Length;

    public static float Distance(FBox2 a, FBox2 b)
    {
        var u =
            FVector2.ComponentMax(
                FVector2.Zero,
                a.Min - b.Max);

        var v =
            FVector2.ComponentMax(
                FVector2.Zero,
                b.Min - a.Max);

        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }

    public bool ContainsInclusive(
        FVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;

    public bool ContainsExclusive(
        FVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;

    public bool ContainsInclusive(FBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    public bool ContainsExclusive(FBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    public override string ToString() => $"[{Min}, {Max}]";

    public bool Collides(FBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}