
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 4-dimensional vector with components of type float.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FVector4 
{
    /// <summary>
    /// The X component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public float X;
    
    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public float Y;
    
    /// <summary>
    /// The Z component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public float Z;
    
    /// <summary>
    /// The W component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public float W;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="FVector4"/> struct.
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
    public FVector4(float x, float y, float z, float w) {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="FVector4"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public FVector4(FVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
    }
    
    /// <summary>
        /// Initializes a new instance of the <see cref="FVector4"/> struct by copying int vector.
        /// </summary>
        /// <param name="other">The int vector to copy.</param>
        public FVector4(IVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
        }
    /// <summary>
    /// Initializes a new instance of the <see cref="FVector4"/> struct from a FVector3 by adding 3 component from parameter.
    /// </summary>
    /// <param name="other">The FVector3 to convert.</param>
    /// <param name="w">The W component of the vector.</param>
    public FVector4(FVector3 other, float w = default) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = w;
    }
    /// <summary>
    /// Red component of the vector.
    /// </summary>
    public float R => X;
    
    /// <summary>
    /// Green component of the vector.
    /// </summary>
    public float G => Y;
    
    /// <summary>
    /// Blue component of the vector.
    /// </summary>
    public float B => Z;
    
    /// <summary>
    /// Alpha component of the vector.
    /// </summary>
    public float A => W;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public float LengthSquared =>X * X + Y * Y + Z * Z + W * W;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public float Length => MathF.Sqrt(LengthSquared);
    public FVector4 Normalized =>X == (float)0 && Y == (float)0 && Z == (float)0 && W == (float)0? FVector4.Zero : new FVector4((float)X, (float)Y, (float)Z, (float)W) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static FVector4 Zero => new((float)0, (float)0, (float)0, (float)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static FVector4 One => new((float)1, (float)1, (float)1, (float)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static FVector4 Right => new((float)1, (float)0, (float)0, (float)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static FVector4 Left => new(-(float)1, (float)0, (float)0, (float)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static FVector4 Up => new((float)0, (float)1, (float)0, (float)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static FVector4 Down => new((float)0, -(float)1, (float)0, (float)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static FVector4 Forward => new((float)0, (float)0, (float)1, (float)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static FVector4 Backward => new((float)0, (float)0, -(float)1, (float)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive W direction.
    /// </summary>
    /// <returns>A unit vector in the positive W direction.</returns>
    public static FVector4 Ana => new((float)0, (float)0, (float)0, (float)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative W direction.
    /// </summary>
    /// <returns>A unit vector in the negative W direction.</returns>
    public static FVector4 Kata => new((float)0, (float)0, (float)0, -(float)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4}, {Z:E4}, {W:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)MathF.Floor(X * 1e4f)) * 1099511628211UL;
            hash = (hash ^ (ulong)MathF.Floor(Y * 1e4f)) * 1099511628211UL;
            hash = (hash ^ (ulong)MathF.Floor(Z * 1e4f)) * 1099511628211UL;
            hash = (hash ^ (ulong)MathF.Floor(W * 1e4f)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static float DistanceSquared(FVector4 a, FVector4 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static float Distance(FVector4 a, FVector4 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static float Dot(FVector4 a, FVector4 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    /// <summary>
    /// Absolute value of a FVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static FVector4 Abs(FVector4 v) => new((float)MathF.Abs(v.X), (float)MathF.Abs(v.Y), (float)MathF.Abs(v.Z), (float)MathF.Abs(v.W));
    /// <summary>
    /// Returns the minimum components of two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static FVector4 ComponentMin(FVector4 a, FVector4 b) => new((float)MathF.Min(a.X, b.X), (float)MathF.Min(a.Y, b.Y), (float)MathF.Min(a.Z, b.Z), (float)MathF.Min(a.W, b.W));
    /// <summary>
    /// Returns the maximum components of two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static FVector4 ComponentMax(FVector4 a, FVector4 b) => new((float)MathF.Max(a.X, b.X), (float)MathF.Max(a.Y, b.Y), (float)MathF.Max(a.Z, b.Z), (float)MathF.Max(a.W, b.W));
    /// <summary>
    /// Returns linearly interpolated vector between two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static FVector4 Lerp(FVector4 a, FVector4 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
    
    /// <summary>
    /// Adds two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static FVector4 operator +(FVector4 a, FVector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    /// <summary>
    /// Subtracts two FVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static FVector4 operator -(FVector4 a, FVector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    /// <summary>
    /// Multiplies a FVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector4 operator *(FVector4 v, float scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar, v.W * scalar);
    /// <summary>
    /// Multiplies a scalar by a FVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector4 operator *(float scalar, FVector4 v) => v * scalar;
    /// <summary>
    /// Multiplies a FVector4 vector component-wise by another FVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static FVector4 operator *(FVector4 a, FVector4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
    /// <summary>
    /// Divides a FVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector4 operator /(FVector4 v, float scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar, v.W / scalar);
    /// <summary>
    /// Divides a scalar by a FVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector4 operator /(float scalar, FVector4 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z, scalar / v.W);
    /// <summary>
    /// Divides a FVector4 vector component-wise by another FVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static FVector4 operator /(FVector4 a, FVector4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
    /// <summary>
    /// Finds a remainder of FVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector4 operator %(FVector4 v, float scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar, v.W % scalar);
    /// <summary>
    /// Finds a remainder of FVector4 vector component-wise by another FVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static FVector4 operator %(FVector4 a, FVector4 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z, a.W % b.W);
    /// <summary>
    /// Negates a FVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static FVector4 operator -(FVector4 v) => new(-v.X, -v.Y, -v.Z, -v.W);
    /// <summary>
    /// Converts a <see cref="FVector4"/> to a <see cref="FQuaternion"/>.
    /// </summary>
    /// <param name="v">The vector to convert.</param>
    /// <returns>The converted quaternion.</returns>
    public static implicit operator FQuaternion(FVector4 v) => new(v.X, v.Y, v.Z, v.W);
    
    

    /// <summary>
    /// Checks if two FVector4 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(FVector4 a, FVector4 b) => MathF.Abs(a.X - b.X) < 1e-4f  &&  MathF.Abs(a.Y - b.Y) < 1e-4f  &&  MathF.Abs(a.Z - b.Z) < 1e-4f  &&  MathF.Abs(a.W - b.W) < 1e-4f ;
    /// <summary>
    /// Checks if two FVector4 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(FVector4 a, FVector4 b) => !(a == b);
    
    public bool Equals(FVector4 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
