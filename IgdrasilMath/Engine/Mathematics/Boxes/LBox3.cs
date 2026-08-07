
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




/// <summary>
/// Represents a 3D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct LBox3
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public LVector3 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public LVector3 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public LVector3 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public LVector3 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public LVector3 HalfSize => Size / 2;
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public LBox3(
        LVector3 min,
        LVector3 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public LBox3(
        long minX, long minY, long minZ, 
        long maxX, long maxY, long maxZ
    )
    {
        Min = new LVector3(
            minX, minY, minZ
        );

        Max = new LVector3(
            maxX, maxY, maxZ
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public LBox3(LBox3 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static LBox3 Union(LBox3 a, LBox3 b)
    {
        return new LBox3(
            LVector3.ComponentMin(a.Min, b.Min),
            LVector3.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static LBox3 Union(LBox3 a, LVector3 b)
    {
        return new LBox3(
            LVector3.ComponentMin(a.Min, b),
            LVector3.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static LBox3 Intersection(LBox3 a, LBox3 b)
    {
        return new LBox3(
            LVector3.ComponentMax(a.Min, b.Min),
            LVector3.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
    public static bool SphereIntersection(
        LBox3 box,
        LVector3 origin,
        long radius)
    {
        var closest =
            LVector3.ComponentMax(
                box.Min,
                LVector3.ComponentMin(origin, box.Max));

        return
            LVector3.DistanceSquared(origin, closest)
            < radius * radius;
    }
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static double Distance(
        LBox3 box,
        LVector3 point) =>
        LVector3.ComponentMax(
            LVector3.Abs(point - box.Center) - box.HalfSize,
            LVector3.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static double DistanceSquared(
        LBox3 box,
        LVector3 point) =>
        LVector3.ComponentMax(
            LVector3.Abs(point - box.Center) - box.HalfSize,
            LVector3.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
    public static double Distance(LBox3 a, LBox3 b)
    {
        var u =
            LVector3.ComponentMax(
                LVector3.Zero,
                a.Min - b.Max);

        var v =
            LVector3.ComponentMax(
                LVector3.Zero,
                b.Min - a.Max);

        return Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static double DistanceSquared(LBox3 a, LBox3 b)
    {
        var u =
            LVector3.ComponentMax(
                LVector3.Zero,
                a.Min - b.Max);

        var v =
            LVector3.ComponentMax(
                LVector3.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        LVector3 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y && 
                point.Z >= Min.Z && point.Z <= Max.Z
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        LVector3 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y && 
                point.Z > Min.Z && point.Z < Max.Z
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(LBox3 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(LBox3 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(LBox3 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}