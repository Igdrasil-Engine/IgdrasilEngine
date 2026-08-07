
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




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
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public FBox2(
        FVector2 min,
        FVector2 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public FBox2(
        float minX, float minY, 
        float maxX, float maxY
    )
    {
        Min = new FVector2(
            minX, minY
        );

        Max = new FVector2(
            maxX, maxY
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public FBox2(FBox2 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static FBox2 Union(FBox2 a, FBox2 b)
    {
        return new FBox2(
            FVector2.ComponentMin(a.Min, b.Min),
            FVector2.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static FBox2 Union(FBox2 a, FVector2 b)
    {
        return new FBox2(
            FVector2.ComponentMin(a.Min, b),
            FVector2.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static FBox2 Intersection(FBox2 a, FBox2 b)
    {
        return new FBox2(
            FVector2.ComponentMax(a.Min, b.Min),
            FVector2.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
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
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static float Distance(
        FBox2 box,
        FVector2 point) =>
        FVector2.ComponentMax(
            FVector2.Abs(point - box.Center) - box.HalfSize,
            FVector2.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static float DistanceSquared(
        FBox2 box,
        FVector2 point) =>
        FVector2.ComponentMax(
            FVector2.Abs(point - box.Center) - box.HalfSize,
            FVector2.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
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
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static float DistanceSquared(FBox2 a, FBox2 b)
    {
        var u =
            FVector2.ComponentMax(
                FVector2.Zero,
                a.Min - b.Max);

        var v =
            FVector2.ComponentMax(
                FVector2.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        FVector2 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        FVector2 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(FBox2 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(FBox2 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(FBox2 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}