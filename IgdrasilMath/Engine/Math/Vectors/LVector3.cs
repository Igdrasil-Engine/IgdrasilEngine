
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    




/// <summary>
/// Represents a 3-dimensional vector with components of type long.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct LVector3 
{
    /// <summary>
    /// The X component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public long X;
    
    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public long Y;
    
    /// <summary>
    /// The Z component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public long Z;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="LVector3"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    /// <param name="z">The Z component of the vector.</param>
    /// 
    public LVector3(long x, long y, long z) {
        X = x;
        Y = y;
        Z = z;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="LVector3"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public LVector3(LVector3 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="LVector3"/> struct from a LVector4 by dropping extra components.
    /// </summary>
    /// <param name="other">The LVector4 to convert.</param>
    public LVector3(LVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="LVector3"/> struct from a LVector2 by adding 2 component from parameter.
    /// </summary>
    /// <param name="other">The LVector2 to convert.</param>
    /// <param name="z">The Z component of the vector.</param>
    public LVector3(LVector2 other, long z = default) {
        X = other.X;
        Y = other.Y;
        Z = z;
    }
    /// <summary>
    /// Red component of the vector.
    /// </summary>
    public long R => X;
    
    /// <summary>
    /// Green component of the vector.
    /// </summary>
    public long G => Y;
    
    /// <summary>
    /// Blue component of the vector.
    /// </summary>
    public long B => Z;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public long LengthSquared =>X * X + Y * Y + Z * Z;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public double Length => System.Math.Sqrt(LengthSquared);
    public DVector3 Normalized =>X == (long)0 && Y == (long)0 && Z == (long)0? DVector3.Zero : new DVector3((double)X, (double)Y, (double)Z) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static LVector3 Zero => new((long)0, (long)0, (long)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static LVector3 One => new((long)1, (long)1, (long)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static LVector3 Right => new((long)1, (long)0, (long)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static LVector3 Left => new(-(long)1, (long)0, (long)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static LVector3 Up => new((long)0, (long)1, (long)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static LVector3 Down => new((long)0, -(long)1, (long)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static LVector3 Forward => new((long)0, (long)0, (long)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static LVector3 Backward => new((long)0, (long)0, -(long)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4}, {Z:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)X) * 1099511628211UL;
            hash = (hash ^ (ulong)Y) * 1099511628211UL;
            hash = (hash ^ (ulong)Z) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static long DistanceSquared(LVector3 a, LVector3 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static double Distance(LVector3 a, LVector3 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static long Dot(LVector3 a, LVector3 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    /// <summary>
    /// Calculates the cross product of two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The cross product of the two vectors.</returns>
    public static LVector3 Cross(LVector3 a, LVector3 b) {
        return new LVector3(
            a.Y * b.Z - a.Z * b.Y,
            a.Z * b.X - a.X * b.Z,
            a.X * b.Y - a.Y * b.X
        );
    }
    
    /// <summary>
    /// Absolute value of a LVector3 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static LVector3 Abs(LVector3 v) => new((long)System.Math.Abs(v.X), (long)System.Math.Abs(v.Y), (long)System.Math.Abs(v.Z));
    /// <summary>
    /// Returns the minimum components of two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static LVector3 ComponentMin(LVector3 a, LVector3 b) => new((long)System.Math.Min(a.X, b.X), (long)System.Math.Min(a.Y, b.Y), (long)System.Math.Min(a.Z, b.Z));
    /// <summary>
    /// Returns the maximum components of two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static LVector3 ComponentMax(LVector3 a, LVector3 b) => new((long)System.Math.Max(a.X, b.X), (long)System.Math.Max(a.Y, b.Y), (long)System.Math.Max(a.Z, b.Z));
    /// <summary>
    /// Returns linearly interpolated vector between two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static DVector3 Lerp(LVector3 a, LVector3 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t));
    
    /// <summary>
    /// Adds two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static LVector3 operator +(LVector3 a, LVector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    /// <summary>
    /// Subtracts two LVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static LVector3 operator -(LVector3 a, LVector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    /// <summary>
    /// Multiplies a LVector3 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector3 operator *(LVector3 v, long scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar);
    /// <summary>
    /// Multiplies a scalar by a LVector3 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector3 operator *(long scalar, LVector3 v) => v * scalar;
    /// <summary>
    /// Multiplies a LVector3 vector component-wise by another LVector3 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static LVector3 operator *(LVector3 a, LVector3 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
    /// <summary>
    /// Divides a LVector3 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector3 operator /(LVector3 v, long scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar);
    /// <summary>
    /// Divides a scalar by a LVector3 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector3 operator /(long scalar, LVector3 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z);
    /// <summary>
    /// Divides a LVector3 vector component-wise by another LVector3 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static LVector3 operator /(LVector3 a, LVector3 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
    /// <summary>
    /// Finds a remainder of LVector3 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector3 operator %(LVector3 v, long scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar);
    /// <summary>
    /// Finds a remainder of LVector3 vector component-wise by another LVector3 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static LVector3 operator %(LVector3 a, LVector3 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z);
    /// <summary>
    /// Negates a LVector3 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static LVector3 operator -(LVector3 v) => new(-v.X, -v.Y, -v.Z);

    /// <summary>
    /// Checks if two LVector3 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(LVector3 a, LVector3 b) => a.X == b.X  &&  a.Y == b.Y  &&  a.Z == b.Z ;
    /// <summary>
    /// Checks if two LVector3 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(LVector3 a, LVector3 b) => !(a == b);
    
    public bool Equals(LVector3 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
