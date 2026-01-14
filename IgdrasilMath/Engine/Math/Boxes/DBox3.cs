
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Boxes;




/// <summary>
/// Represents a 3D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DBox3
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public DVector3 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public DVector3 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public DVector3 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public DVector3 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public DVector3 HalfSize => Size / 2;

    public DBox3(
        DVector3 min,
        DVector3 max)
    {
        Min = min;
        Max = max;
    }

    public DBox3(
        double min0,
                double min1,
                double min2,
                double max0,
        double max1,
        double max2
        
    )
    {
        Min = new DVector3(
            min0, 
                        min1, 
                        min2
                        
        );

        Max = new DVector3(
            max0, 
                        max1, 
                        max2
                        
        );
    }

    public DBox3(DBox3 original)
        : this(original.Min, original.Max) { }

    public static DBox3 Union(DBox3 a, DBox3 b)
    {
        return new DBox3(
            DVector3.ComponentMin(a.Min, b.Min),
            DVector3.ComponentMax(a.Max, b.Max)
        );
    }

    public static DBox3 Intersection(DBox3 a, DBox3 b)
    {
        return new DBox3(
            DVector3.ComponentMax(a.Min, b.Min),
            DVector3.ComponentMin(a.Max, b.Max)
        );
    }

    public static bool SphereIntersection(
        DBox3 box,
        DVector3 origin,
        double radius)
    {
        var closest =
            DVector3.ComponentMax(
                box.Min,
                DVector3.ComponentMin(origin, box.Max));

        return
            DVector3.DistanceSquared(origin, closest)
            < radius * radius;
    }

    public static double Distance(
        DBox3 box,
        DVector3 point) =>
        DVector3.ComponentMax(
            DVector3.Abs(point - box.Center) - box.HalfSize,
            DVector3.Zero
        ).Length;

    public static double Distance(DBox3 a, DBox3 b)
    {
        var u =
            DVector3.ComponentMax(
                DVector3.Zero,
                a.Min - b.Max);

        var v =
            DVector3.ComponentMax(
                DVector3.Zero,
                b.Min - a.Max);

        return System.Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }

    public bool ContainsInclusive(
        DVector3 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y && 
                point.Z >= Min.Z && point.Z <= Max.Z
                ;

    public bool ContainsExclusive(
        DVector3 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y && 
                point.Z > Min.Z && point.Z < Max.Z
                ;

    public bool ContainsInclusive(DBox3 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    public bool ContainsExclusive(DBox3 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    public override string ToString() => $"[{Min}, {Max}]";

    public bool Collides(DBox3 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}