
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Boxes;




/// <summary>
/// Represents a 2D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DBox2
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public DVector2 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public DVector2 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public DVector2 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public DVector2 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public DVector2 HalfSize => Size / 2;

    public DBox2(
        DVector2 min,
        DVector2 max)
    {
        Min = min;
        Max = max;
    }

    public DBox2(
        double min0,
                double min1,
                double max0,
        double max1
        
    )
    {
        Min = new DVector2(
            min0, 
                        min1
                        
        );

        Max = new DVector2(
            max0, 
                        max1
                        
        );
    }

    public DBox2(DBox2 original)
        : this(original.Min, original.Max) { }

    public static DBox2 Union(DBox2 a, DBox2 b)
    {
        return new DBox2(
            DVector2.ComponentMin(a.Min, b.Min),
            DVector2.ComponentMax(a.Max, b.Max)
        );
    }

    public static DBox2 Intersection(DBox2 a, DBox2 b)
    {
        return new DBox2(
            DVector2.ComponentMax(a.Min, b.Min),
            DVector2.ComponentMin(a.Max, b.Max)
        );
    }

    public static bool SphereIntersection(
        DBox2 box,
        DVector2 origin,
        double radius)
    {
        var closest =
            DVector2.ComponentMax(
                box.Min,
                DVector2.ComponentMin(origin, box.Max));

        return
            DVector2.DistanceSquared(origin, closest)
            < radius * radius;
    }

    public static double Distance(
        DBox2 box,
        DVector2 point) =>
        DVector2.ComponentMax(
            DVector2.Abs(point - box.Center) - box.HalfSize,
            DVector2.Zero
        ).Length;

    public static double Distance(DBox2 a, DBox2 b)
    {
        var u =
            DVector2.ComponentMax(
                DVector2.Zero,
                a.Min - b.Max);

        var v =
            DVector2.ComponentMax(
                DVector2.Zero,
                b.Min - a.Max);

        return System.Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }

    public bool ContainsInclusive(
        DVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;

    public bool ContainsExclusive(
        DVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;

    public bool ContainsInclusive(DBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    public bool ContainsExclusive(DBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    public override string ToString() => $"[{Min}, {Max}]";

    public bool Collides(DBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}