
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Boxes;




/// <summary>
/// Represents a 3D box defined by minimum and maximum corners.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FBox3
{
    /// <summary>
    /// The minimum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public FVector3 Min;

    /// <summary>
    /// The maximum corner of the box.
    /// </summary>
    [SerializableField, ShowInInspector]
    public FVector3 Max;

    /// <summary>
    /// The center point of the box.
    /// </summary>
    public FVector3 Center => (Min + Max) / 2;

    /// <summary>
    /// The size of the box along each dimension.
    /// </summary>
    public FVector3 Size => Max - Min;

    /// <summary>
    /// Half the size of the box along each dimension.
    /// </summary>
    public FVector3 HalfSize => Size / 2;
    /// <summary>
    /// Constructs a box from minimum and maximum corner vectors.
    /// </summary>
    public FBox3(
        FVector3 min,
        FVector3 max)
    {
        Min = min;
        Max = max;
    }
    /// <summary>
    /// Constructs a box from individual minimum and maximum components.
    /// </summary>
    public FBox3(
        float minX, float minY, float minZ, 
        float maxX, float maxY, float maxZ
    )
    {
        Min = new FVector3(
            minX, minY, minZ
        );

        Max = new FVector3(
            maxX, maxY, maxZ
        );
    }
    /// <summary>
    /// Copy constructor.
    /// </summary>
    public FBox3(FBox3 original)
        : this(original.Min, original.Max) { }
    /// <summary>
    /// Creates the union of two boxes.
    /// </summary>
    public static FBox3 Union(FBox3 a, FBox3 b)
    {
        return new FBox3(
            FVector3.ComponentMin(a.Min, b.Min),
            FVector3.ComponentMax(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Creates the union of box and vector.
    /// </summary>
    public static FBox3 Union(FBox3 a, FVector3 b)
    {
        return new FBox3(
            FVector3.ComponentMin(a.Min, b),
            FVector3.ComponentMax(a.Max, b)
        );
    }
    /// <summary>
    /// Creates the intersection of two boxes.
    /// </summary>
    public static FBox3 Intersection(FBox3 a, FBox3 b)
    {
        return new FBox3(
            FVector3.ComponentMax(a.Min, b.Min),
            FVector3.ComponentMin(a.Max, b.Max)
        );
    }
    /// <summary>
    /// Checks if a sphere intersects with the box.
    /// </summary>
    public static bool SphereIntersection(
        FBox3 box,
        FVector3 origin,
        float radius)
    {
        var closest =
            FVector3.ComponentMax(
                box.Min,
                FVector3.ComponentMin(origin, box.Max));

        return
            FVector3.DistanceSquared(origin, closest)
            < radius * radius;
    }
    /// <summary>
    /// Calculates the distance from a point to the box.
    /// </summary>
    public static float Distance(
        FBox3 box,
        FVector3 point) =>
        FVector3.ComponentMax(
            FVector3.Abs(point - box.Center) - box.HalfSize,
            FVector3.Zero
        ).Length;
    /// <summary>
    /// Calculates the squared distance from a point to the box.
    /// </summary>
    public static float DistanceSquared(
        FBox3 box,
        FVector3 point) =>
        FVector3.ComponentMax(
            FVector3.Abs(point - box.Center) - box.HalfSize,
            FVector3.Zero
        ).LengthSquared;
    /// <summary>
    /// Calculates the distance between two boxes.
    /// </summary>
    public static float Distance(FBox3 a, FBox3 b)
    {
        var u =
            FVector3.ComponentMax(
                FVector3.Zero,
                a.Min - b.Max);

        var v =
            FVector3.ComponentMax(
                FVector3.Zero,
                b.Min - a.Max);

        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    /// <summary>
    /// Calculates the squared distance between two boxes.
    /// </summary>
    public static float DistanceSquared(FBox3 a, FBox3 b)
    {
        var u =
            FVector3.ComponentMax(
                FVector3.Zero,
                a.Min - b.Max);

        var v =
            FVector3.ComponentMax(
                FVector3.Zero,
                b.Min - a.Max);

        return u.LengthSquared + v.LengthSquared;
    }
    /// <summary>
    /// Checks if a point is inside the box (inclusive).
    /// </summary>
    public bool ContainsInclusive(
        FVector3 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y && 
                point.Z >= Min.Z && point.Z <= Max.Z
                ;
    /// <summary>
    /// Checks if a point is inside the box (exclusive).
    /// </summary>
    public bool ContainsExclusive(
        FVector3 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y && 
                point.Z > Min.Z && point.Z < Max.Z
                ;
    /// <summary>
    /// Checks if another box is entirely inside this box (inclusive).
    /// </summary>
    public bool ContainsInclusive(FBox3 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    /// <summary>
    /// Checks if another box is entirely inside this box (exclusive).
    /// </summary>
    public bool ContainsExclusive(FBox3 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    /// <summary>
    /// Returns a string representation of the box.
    /// </summary>
    public override string ToString() => $"[{Min}, {Max}]";

    /// <summary>
    /// Checks if this box collides with another box.
    /// </summary>
    public bool Collides(FBox3 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}