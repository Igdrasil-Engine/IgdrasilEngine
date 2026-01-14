
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Boxes;




/// <summary>
/// Represents a 2D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct LBox2
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public LVector2 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public LVector2 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public LVector2 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public LVector2 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public LVector2 HalfSize => Size / 2;

    public LBox2(
        LVector2 min,
        LVector2 max)
    {
        Min = min;
        Max = max;
    }

    public LBox2(
        long min0,
                long min1,
                long max0,
        long max1
        
    )
    {
        Min = new LVector2(
            min0, 
                        min1
                        
        );

        Max = new LVector2(
            max0, 
                        max1
                        
        );
    }

    public LBox2(LBox2 original)
        : this(original.Min, original.Max) { }

    public static LBox2 Union(LBox2 a, LBox2 b)
    {
        return new LBox2(
            LVector2.ComponentMin(a.Min, b.Min),
            LVector2.ComponentMax(a.Max, b.Max)
        );
    }

    public static LBox2 Intersection(LBox2 a, LBox2 b)
    {
        return new LBox2(
            LVector2.ComponentMax(a.Min, b.Min),
            LVector2.ComponentMin(a.Max, b.Max)
        );
    }

    public static bool SphereIntersection(
        LBox2 box,
        LVector2 origin,
        long radius)
    {
        var closest =
            LVector2.ComponentMax(
                box.Min,
                LVector2.ComponentMin(origin, box.Max));

        return
            LVector2.DistanceSquared(origin, closest)
            < radius * radius;
    }

    public static double Distance(
        LBox2 box,
        LVector2 point) =>
        LVector2.ComponentMax(
            LVector2.Abs(point - box.Center) - box.HalfSize,
            LVector2.Zero
        ).Length;

    public static double Distance(LBox2 a, LBox2 b)
    {
        var u =
            LVector2.ComponentMax(
                LVector2.Zero,
                a.Min - b.Max);

        var v =
            LVector2.ComponentMax(
                LVector2.Zero,
                b.Min - a.Max);

        return System.Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }

    public bool ContainsInclusive(
        LVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;

    public bool ContainsExclusive(
        LVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;

    public bool ContainsInclusive(LBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    public bool ContainsExclusive(LBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    public override string ToString() => $"[{Min}, {Max}]";

    public bool Collides(LBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}