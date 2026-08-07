
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




/// <summary>
/// Represents a 3D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct IBox3
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public IVector3 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public IVector3 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public IVector3 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public IVector3 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public IVector3 HalfSize => Size / 2;
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public IBox3(
        IVector3 min,
        IVector3 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public IBox3(
        int minX, int minY, int minZ, 
        int maxX, int maxY, int maxZ
    )
    {
        Min = new IVector3(
            minX, minY, minZ
        );

        Max = new IVector3(
            maxX, maxY, maxZ
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public IBox3(IBox3 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static IBox3 Union(IBox3 a, IBox3 b)
    {
        return new IBox3(
            IVector3.ComponentMin(a.Min, b.Min),
            IVector3.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static IBox3 Union(IBox3 a, IVector3 b)
    {
        return new IBox3(
            IVector3.ComponentMin(a.Min, b),
            IVector3.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static IBox3 Intersection(IBox3 a, IBox3 b)
    {
        return new IBox3(
            IVector3.ComponentMax(a.Min, b.Min),
            IVector3.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
    public static bool SphereIntersection(
        IBox3 box,
        IVector3 origin,
        int radius)
    {
        var closest =
            IVector3.ComponentMax(
                box.Min,
                IVector3.ComponentMin(origin, box.Max));

        return
            IVector3.DistanceSquared(origin, closest)
            < radius * radius;
    }
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static float Distance(
        IBox3 box,
        IVector3 point) =>
        IVector3.ComponentMax(
            IVector3.Abs(point - box.Center) - box.HalfSize,
            IVector3.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static float DistanceSquared(
        IBox3 box,
        IVector3 point) =>
        IVector3.ComponentMax(
            IVector3.Abs(point - box.Center) - box.HalfSize,
            IVector3.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
    public static float Distance(IBox3 a, IBox3 b)
    {
        var u =
            IVector3.ComponentMax(
                IVector3.Zero,
                a.Min - b.Max);

        var v =
            IVector3.ComponentMax(
                IVector3.Zero,
                b.Min - a.Max);

        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static float DistanceSquared(IBox3 a, IBox3 b)
    {
        var u =
            IVector3.ComponentMax(
                IVector3.Zero,
                a.Min - b.Max);

        var v =
            IVector3.ComponentMax(
                IVector3.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        IVector3 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y && 
                point.Z >= Min.Z && point.Z <= Max.Z
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        IVector3 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y && 
                point.Z > Min.Z && point.Z < Max.Z
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(IBox3 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(IBox3 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(IBox3 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}