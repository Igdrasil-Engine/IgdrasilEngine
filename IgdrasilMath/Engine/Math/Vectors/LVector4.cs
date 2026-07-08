
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    




/// <summary>
/// Represents a 4-dimensional vector with components of type long.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct LVector4 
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
    /// The W component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public long W;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="LVector4"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    /// <param name="z">The Z component of the vector.</param>
    /// 
    /// <param name="w">The W component of the vector.</param>
    /// 
    public LVector4(long x, long y, long z, long w) {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="LVector4"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public LVector4(LVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="LVector4"/> struct from a LVector3 by adding 3 component from parameter.
    /// </summary>
    /// <param name="other">The LVector3 to convert.</param>
    /// <param name="w">The W component of the vector.</param>
    public LVector4(LVector3 other, long w = default) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = w;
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
    /// Alpha component of the vector.
    /// </summary>
    public long A => W;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public long LengthSquared =>X * X + Y * Y + Z * Z + W * W;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public double Length => System.Math.Sqrt(LengthSquared);
    public DVector4 Normalized =>X == (long)0 && Y == (long)0 && Z == (long)0 && W == (long)0? DVector4.Zero : new DVector4((double)X, (double)Y, (double)Z, (double)W) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static LVector4 Zero => new((long)0, (long)0, (long)0, (long)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static LVector4 One => new((long)1, (long)1, (long)1, (long)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static LVector4 Right => new((long)1, (long)0, (long)0, (long)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static LVector4 Left => new(-(long)1, (long)0, (long)0, (long)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static LVector4 Up => new((long)0, (long)1, (long)0, (long)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static LVector4 Down => new((long)0, -(long)1, (long)0, (long)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static LVector4 Forward => new((long)0, (long)0, (long)1, (long)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static LVector4 Backward => new((long)0, (long)0, -(long)1, (long)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive W direction.
    /// </summary>
    /// <returns>A unit vector in the positive W direction.</returns>
    public static LVector4 Ana => new((long)0, (long)0, (long)0, (long)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative W direction.
    /// </summary>
    /// <returns>A unit vector in the negative W direction.</returns>
    public static LVector4 Kata => new((long)0, (long)0, (long)0, -(long)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4}, {Z:E4}, {W:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)X) * 1099511628211UL;
            hash = (hash ^ (ulong)Y) * 1099511628211UL;
            hash = (hash ^ (ulong)Z) * 1099511628211UL;
            hash = (hash ^ (ulong)W) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static long DistanceSquared(LVector4 a, LVector4 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static double Distance(LVector4 a, LVector4 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static long Dot(LVector4 a, LVector4 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    /// <summary>
    /// Absolute value of a LVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static LVector4 Abs(LVector4 v) => new((long)System.Math.Abs(v.X), (long)System.Math.Abs(v.Y), (long)System.Math.Abs(v.Z), (long)System.Math.Abs(v.W));
    /// <summary>
    /// Returns the minimum components of two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static LVector4 ComponentMin(LVector4 a, LVector4 b) => new((long)System.Math.Min(a.X, b.X), (long)System.Math.Min(a.Y, b.Y), (long)System.Math.Min(a.Z, b.Z), (long)System.Math.Min(a.W, b.W));
    /// <summary>
    /// Returns the maximum components of two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static LVector4 ComponentMax(LVector4 a, LVector4 b) => new((long)System.Math.Max(a.X, b.X), (long)System.Math.Max(a.Y, b.Y), (long)System.Math.Max(a.Z, b.Z), (long)System.Math.Max(a.W, b.W));
    /// <summary>
    /// Returns linearly interpolated vector between two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static DVector4 Lerp(LVector4 a, LVector4 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
    
    /// <summary>
    /// Adds two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static LVector4 operator +(LVector4 a, LVector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    /// <summary>
    /// Subtracts two LVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static LVector4 operator -(LVector4 a, LVector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    /// <summary>
    /// Multiplies a LVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector4 operator *(LVector4 v, long scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar, v.W * scalar);
    /// <summary>
    /// Multiplies a scalar by a LVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector4 operator *(long scalar, LVector4 v) => v * scalar;
    /// <summary>
    /// Multiplies a LVector4 vector component-wise by another LVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static LVector4 operator *(LVector4 a, LVector4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
    /// <summary>
    /// Divides a LVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector4 operator /(LVector4 v, long scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar, v.W / scalar);
    /// <summary>
    /// Divides a scalar by a LVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector4 operator /(long scalar, LVector4 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z, scalar / v.W);
    /// <summary>
    /// Divides a LVector4 vector component-wise by another LVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static LVector4 operator /(LVector4 a, LVector4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
    /// <summary>
    /// Finds a remainder of LVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static LVector4 operator %(LVector4 v, long scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar, v.W % scalar);
    /// <summary>
    /// Finds a remainder of LVector4 vector component-wise by another LVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static LVector4 operator %(LVector4 a, LVector4 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z, a.W % b.W);
    /// <summary>
    /// Negates a LVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static LVector4 operator -(LVector4 v) => new(-v.X, -v.Y, -v.Z, -v.W);

    /// <summary>
    /// Checks if two LVector4 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(LVector4 a, LVector4 b) => a.X == b.X  &&  a.Y == b.Y  &&  a.Z == b.Z  &&  a.W == b.W ;
    /// <summary>
    /// Checks if two LVector4 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(LVector4 a, LVector4 b) => !(a == b);
    
    public bool Equals(LVector4 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
