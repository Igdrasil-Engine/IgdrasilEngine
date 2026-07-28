
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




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
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public DBox2(
        DVector2 min,
        DVector2 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public DBox2(
        double minX, double minY, 
        double maxX, double maxY
    )
    {
        Min = new DVector2(
            minX, minY
        );

        Max = new DVector2(
            maxX, maxY
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public DBox2(DBox2 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static DBox2 Union(DBox2 a, DBox2 b)
    {
        return new DBox2(
            DVector2.ComponentMin(a.Min, b.Min),
            DVector2.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static DBox2 Union(DBox2 a, DVector2 b)
    {
        return new DBox2(
            DVector2.ComponentMin(a.Min, b),
            DVector2.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static DBox2 Intersection(DBox2 a, DBox2 b)
    {
        return new DBox2(
            DVector2.ComponentMax(a.Min, b.Min),
            DVector2.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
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
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static double Distance(
        DBox2 box,
        DVector2 point) =>
        DVector2.ComponentMax(
            DVector2.Abs(point - box.Center) - box.HalfSize,
            DVector2.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static double DistanceSquared(
        DBox2 box,
        DVector2 point) =>
        DVector2.ComponentMax(
            DVector2.Abs(point - box.Center) - box.HalfSize,
            DVector2.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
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

        return Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static double DistanceSquared(DBox2 a, DBox2 b)
    {
        var u =
            DVector2.ComponentMax(
                DVector2.Zero,
                a.Min - b.Max);

        var v =
            DVector2.ComponentMax(
                DVector2.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        DVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        DVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(DBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(DBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(DBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}