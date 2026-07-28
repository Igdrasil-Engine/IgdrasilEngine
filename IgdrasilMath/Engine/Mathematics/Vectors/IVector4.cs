
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 4-dimensional vector with components of type int.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct IVector4 
{
    /// <summary>
    /// The X component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public int X;
    
    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public int Y;
    
    /// <summary>
    /// The Z component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public int Z;
    
    /// <summary>
    /// The W component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public int W;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="IVector4"/> struct.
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
    public IVector4(int x, int y, int z, int w) {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="IVector4"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public IVector4(IVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="IVector4"/> struct from a IVector3 by adding 3 component from parameter.
    /// </summary>
    /// <param name="other">The IVector3 to convert.</param>
    /// <param name="w">The W component of the vector.</param>
    public IVector4(IVector3 other, int w = default) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = w;
    }
    /// <summary>
    /// Red component of the vector.
    /// </summary>
    public int R => X;
    
    /// <summary>
    /// Green component of the vector.
    /// </summary>
    public int G => Y;
    
    /// <summary>
    /// Blue component of the vector.
    /// </summary>
    public int B => Z;
    
    /// <summary>
    /// Alpha component of the vector.
    /// </summary>
    public int A => W;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public int LengthSquared =>X * X + Y * Y + Z * Z + W * W;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public float Length => MathF.Sqrt(LengthSquared);
    public FVector4 Normalized =>X == (int)0 && Y == (int)0 && Z == (int)0 && W == (int)0? FVector4.Zero : new FVector4((float)X, (float)Y, (float)Z, (float)W) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static IVector4 Zero => new((int)0, (int)0, (int)0, (int)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static IVector4 One => new((int)1, (int)1, (int)1, (int)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static IVector4 Right => new((int)1, (int)0, (int)0, (int)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static IVector4 Left => new(-(int)1, (int)0, (int)0, (int)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static IVector4 Up => new((int)0, (int)1, (int)0, (int)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static IVector4 Down => new((int)0, -(int)1, (int)0, (int)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static IVector4 Forward => new((int)0, (int)0, (int)1, (int)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static IVector4 Backward => new((int)0, (int)0, -(int)1, (int)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive W direction.
    /// </summary>
    /// <returns>A unit vector in the positive W direction.</returns>
    public static IVector4 Ana => new((int)0, (int)0, (int)0, (int)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative W direction.
    /// </summary>
    /// <returns>A unit vector in the negative W direction.</returns>
    public static IVector4 Kata => new((int)0, (int)0, (int)0, -(int)1);
    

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
    /// Calculates the squared distance between two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static int DistanceSquared(IVector4 a, IVector4 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static float Distance(IVector4 a, IVector4 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static int Dot(IVector4 a, IVector4 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    /// <summary>
    /// Absolute value of a IVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static IVector4 Abs(IVector4 v) => new((int)MathF.Abs(v.X), (int)MathF.Abs(v.Y), (int)MathF.Abs(v.Z), (int)MathF.Abs(v.W));
    /// <summary>
    /// Returns the minimum components of two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static IVector4 ComponentMin(IVector4 a, IVector4 b) => new((int)MathF.Min(a.X, b.X), (int)MathF.Min(a.Y, b.Y), (int)MathF.Min(a.Z, b.Z), (int)MathF.Min(a.W, b.W));
    /// <summary>
    /// Returns the maximum components of two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static IVector4 ComponentMax(IVector4 a, IVector4 b) => new((int)MathF.Max(a.X, b.X), (int)MathF.Max(a.Y, b.Y), (int)MathF.Max(a.Z, b.Z), (int)MathF.Max(a.W, b.W));
    /// <summary>
    /// Returns linearly interpolated vector between two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static FVector4 Lerp(IVector4 a, IVector4 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
    
    /// <summary>
    /// Adds two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static IVector4 operator +(IVector4 a, IVector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    /// <summary>
    /// Subtracts two IVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static IVector4 operator -(IVector4 a, IVector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    /// <summary>
    /// Multiplies a IVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector4 operator *(IVector4 v, int scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar, v.W * scalar);
    /// <summary>
    /// Multiplies a scalar by a IVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector4 operator *(int scalar, IVector4 v) => v * scalar;
    /// <summary>
    /// Multiplies a IVector4 vector component-wise by another IVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static IVector4 operator *(IVector4 a, IVector4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
    /// <summary>
    /// Divides a IVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector4 operator /(IVector4 v, int scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar, v.W / scalar);
    /// <summary>
    /// Divides a scalar by a IVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector4 operator /(int scalar, IVector4 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z, scalar / v.W);
    /// <summary>
    /// Divides a IVector4 vector component-wise by another IVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static IVector4 operator /(IVector4 a, IVector4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
    /// <summary>
    /// Finds a remainder of IVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector4 operator %(IVector4 v, int scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar, v.W % scalar);
    /// <summary>
    /// Finds a remainder of IVector4 vector component-wise by another IVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static IVector4 operator %(IVector4 a, IVector4 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z, a.W % b.W);
    /// <summary>
    /// Negates a IVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static IVector4 operator -(IVector4 v) => new(-v.X, -v.Y, -v.Z, -v.W);

    /// <summary>
    /// Checks if two IVector4 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(IVector4 a, IVector4 b) => a.X == b.X  &&  a.Y == b.Y  &&  a.Z == b.Z  &&  a.W == b.W ;
    /// <summary>
    /// Checks if two IVector4 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(IVector4 a, IVector4 b) => !(a == b);
    
    public bool Equals(IVector4 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
