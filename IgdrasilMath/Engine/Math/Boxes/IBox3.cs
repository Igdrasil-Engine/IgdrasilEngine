
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Boxes;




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

    public IBox3(
        IVector3 min,
        IVector3 max)
    {
        Min = min;
        Max = max;
    }

    public IBox3(
        int min0,
                int min1,
                int min2,
                int max0,
        int max1,
        int max2
        
    )
    {
        Min = new IVector3(
            min0, 
                        min1, 
                        min2
                        
        );

        Max = new IVector3(
            max0, 
                        max1, 
                        max2
                        
        );
    }

    public IBox3(IBox3 original)
        : this(original.Min, original.Max) { }

    public static IBox3 Union(IBox3 a, IBox3 b)
    {
        return new IBox3(
            IVector3.ComponentMin(a.Min, b.Min),
            IVector3.ComponentMax(a.Max, b.Max)
        );
    }

    public static IBox3 Intersection(IBox3 a, IBox3 b)
    {
        return new IBox3(
            IVector3.ComponentMax(a.Min, b.Min),
            IVector3.ComponentMin(a.Max, b.Max)
        );
    }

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

    public static float Distance(
        IBox3 box,
        IVector3 point) =>
        IVector3.ComponentMax(
            IVector3.Abs(point - box.Center) - box.HalfSize,
            IVector3.Zero
        ).Length;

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

    public bool ContainsInclusive(
        IVector3 point) =>
        point.X >= Min.X && point.X <= Max.X && 
                point.Y >= Min.Y && point.Y <= Max.Y && 
                point.Z >= Min.Z && point.Z <= Max.Z
                ;

    public bool ContainsExclusive(
        IVector3 point) =>
        point.X > Min.X && point.X < Max.X && 
                point.Y > Min.Y && point.Y < Max.Y && 
                point.Z > Min.Z && point.Z < Max.Z
                ;

    public bool ContainsInclusive(IBox3 point) =>
        ContainsInclusive(point.Min) && ContainsInclusive(point.Max);

    public bool ContainsExclusive(IBox3 point) =>
        ContainsExclusive(point.Min) && ContainsExclusive(point.Max);

    public override string ToString() => $"[{Min}, {Max}]";

    public bool Collides(IBox3 aabb) =>
        ContainsInclusive(aabb.Min) || ContainsInclusive(aabb.Max);
}