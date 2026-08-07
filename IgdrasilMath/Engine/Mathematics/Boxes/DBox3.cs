
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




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
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public DBox3(
        DVector3 min,
        DVector3 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public DBox3(
        double minX, double minY, double minZ, 
        double maxX, double maxY, double maxZ
    )
    {
        Min = new DVector3(
            minX, minY, minZ
        );

        Max = new DVector3(
            maxX, maxY, maxZ
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public DBox3(DBox3 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static DBox3 Union(DBox3 a, DBox3 b)
    {
        return new DBox3(
            DVector3.ComponentMin(a.Min, b.Min),
            DVector3.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static DBox3 Union(DBox3 a, DVector3 b)
    {
        return new DBox3(
            DVector3.ComponentMin(a.Min, b),
            DVector3.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static DBox3 Intersection(DBox3 a, DBox3 b)
    {
        return new DBox3(
            DVector3.ComponentMax(a.Min, b.Min),
            DVector3.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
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
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static double Distance(
        DBox3 box,
        DVector3 point) =>
        DVector3.ComponentMax(
            DVector3.Abs(point - box.Center) - box.HalfSize,
            DVector3.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static double DistanceSquared(
        DBox3 box,
        DVector3 point) =>
        DVector3.ComponentMax(
            DVector3.Abs(point - box.Center) - box.HalfSize,
            DVector3.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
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

        return Math.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static double DistanceSquared(DBox3 a, DBox3 b)
    {
        var u =
            DVector3.ComponentMax(
                DVector3.Zero,
                a.Min - b.Max);

        var v =
            DVector3.ComponentMax(
                DVector3.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        DVector3 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y && 
                point.Z >= Min.Z && point.Z <= Max.Z
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        DVector3 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y && 
                point.Z > Min.Z && point.Z < Max.Z
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(DBox3 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(DBox3 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(DBox3 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}