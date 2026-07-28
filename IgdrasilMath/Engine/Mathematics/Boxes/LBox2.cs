
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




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
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public LBox2(
        LVector2 min,
        LVector2 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public LBox2(
        long minX, long minY, 
        long maxX, long maxY
    )
    {
        Min = new LVector2(
            minX, minY
        );

        Max = new LVector2(
            maxX, maxY
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public LBox2(LBox2 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static LBox2 Union(LBox2 a, LBox2 b)
    {
        return new LBox2(
            LVector2.ComponentMin(a.Min, b.Min),
            LVector2.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static LBox2 Union(LBox2 a, LVector2 b)
    {
        return new LBox2(
            LVector2.ComponentMin(a.Min, b),
            LVector2.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static LBox2 Intersection(LBox2 a, LBox2 b)
    {
        return new LBox2(
            LVector2.ComponentMax(a.Min, b.Min),
            LVector2.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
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
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static double Distance(
        LBox2 box,
        LVector2 point) =>
        LVector2.ComponentMax(
            LVector2.Abs(point - box.Center) - box.HalfSize,
            LVector2.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static double DistanceSquared(
        LBox2 box,
        LVector2 point) =>
        LVector2.ComponentMax(
            LVector2.Abs(point - box.Center) - box.HalfSize,
            LVector2.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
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

        return Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static double DistanceSquared(LBox2 a, LBox2 b)
    {
        var u =
            LVector2.ComponentMax(
                LVector2.Zero,
                a.Min - b.Max);

        var v =
            LVector2.ComponentMax(
                LVector2.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        LVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        LVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(LBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(LBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(LBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}