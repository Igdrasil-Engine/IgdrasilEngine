
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




/// <summary>
/// Represents a 2D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct IBox2
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public IVector2 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public IVector2 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public IVector2 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public IVector2 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public IVector2 HalfSize => Size / 2;
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public IBox2(
        IVector2 min,
        IVector2 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public IBox2(
        int minX, int minY, 
        int maxX, int maxY
    )
    {
        Min = new IVector2(
            minX, minY
        );

        Max = new IVector2(
            maxX, maxY
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public IBox2(IBox2 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static IBox2 Union(IBox2 a, IBox2 b)
    {
        return new IBox2(
            IVector2.ComponentMin(a.Min, b.Min),
            IVector2.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static IBox2 Union(IBox2 a, IVector2 b)
    {
        return new IBox2(
            IVector2.ComponentMin(a.Min, b),
            IVector2.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static IBox2 Intersection(IBox2 a, IBox2 b)
    {
        return new IBox2(
            IVector2.ComponentMax(a.Min, b.Min),
            IVector2.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
    public static bool SphereIntersection(
        IBox2 box,
        IVector2 origin,
        int radius)
    {
        var closest =
            IVector2.ComponentMax(
                box.Min,
                IVector2.ComponentMin(origin, box.Max));

        return
            IVector2.DistanceSquared(origin, closest)
            < radius * radius;
    }
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static float Distance(
        IBox2 box,
        IVector2 point) =>
        IVector2.ComponentMax(
            IVector2.Abs(point - box.Center) - box.HalfSize,
            IVector2.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static float DistanceSquared(
        IBox2 box,
        IVector2 point) =>
        IVector2.ComponentMax(
            IVector2.Abs(point - box.Center) - box.HalfSize,
            IVector2.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
    public static float Distance(IBox2 a, IBox2 b)
    {
        var u =
            IVector2.ComponentMax(
                IVector2.Zero,
                a.Min - b.Max);

        var v =
            IVector2.ComponentMax(
                IVector2.Zero,
                b.Min - a.Max);

        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static float DistanceSquared(IBox2 a, IBox2 b)
    {
        var u =
            IVector2.ComponentMax(
                IVector2.Zero,
                a.Min - b.Max);

        var v =
            IVector2.ComponentMax(
                IVector2.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        IVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        IVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(IBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(IBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(IBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}