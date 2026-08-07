
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 2-dimensional vector with components of type float.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FVector2 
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
    /// Initializes a new instance of the <see cref="FVector2"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    public FVector2(float x, float y) {
        X = x;
        Y = y;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="FVector2"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public FVector2(FVector2 other) {
        X = other.X;
        Y = other.Y;
    }
    
    /// <summary>
        /// Initializes a new instance of the <see cref="FVector2"/> struct by copying int vector.
        /// </summary>
        /// <param name="other">The int vector to copy.</param>
        public FVector2(IVector2 other) {
        X = other.X;
        Y = other.Y;
        }
    /// <summary>
    /// Initializes a new instance of the <see cref="FVector2"/> struct from a FVector3 by dropping extra components.
    /// </summary>
    /// <param name="other">The FVector3 to convert.</param>
    public FVector2(FVector3 other) {
        X = other.X;
        Y = other.Y;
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
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public float LengthSquared =>X * X + Y * Y;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public float Length => MathF.Sqrt(LengthSquared);
    public FVector2 Normalized =>X == (float)0 && Y == (float)0? FVector2.Zero : new FVector2((float)X, (float)Y) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static FVector2 Zero => new((float)0, (float)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static FVector2 One => new((float)1, (float)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static FVector2 Right => new((float)1, (float)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static FVector2 Left => new(-(float)1, (float)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static FVector2 Up => new((float)0, (float)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static FVector2 Down => new((float)0, -(float)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)MathF.Floor(X * 1e4f)) * 1099511628211UL;
            hash = (hash ^ (ulong)MathF.Floor(Y * 1e4f)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static float DistanceSquared(FVector2 a, FVector2 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static float Distance(FVector2 a, FVector2 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static float Dot(FVector2 a, FVector2 b) =>a.X * b.X + a.Y * b.Y;
    /// <summary>
    /// Calculates the cross product (as a scalar) of two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The cross product (as a scalar) of the two vectors.</returns>
    public static float Cross(FVector2 a, FVector2 b) {
        return a.X * b.Y - a.Y * b.X;
    }
    
    /// <summary>
    /// Absolute value of a FVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static FVector2 Abs(FVector2 v) => new((float)MathF.Abs(v.X), (float)MathF.Abs(v.Y));
    /// <summary>
    /// Returns the minimum components of two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static FVector2 ComponentMin(FVector2 a, FVector2 b) => new((float)MathF.Min(a.X, b.X), (float)MathF.Min(a.Y, b.Y));
    /// <summary>
    /// Returns the maximum components of two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static FVector2 ComponentMax(FVector2 a, FVector2 b) => new((float)MathF.Max(a.X, b.X), (float)MathF.Max(a.Y, b.Y));
    /// <summary>
    /// Returns linearly interpolated vector between two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static FVector2 Lerp(FVector2 a, FVector2 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));
    
    /// <summary>
    /// Adds two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static FVector2 operator +(FVector2 a, FVector2 b) => new(a.X + b.X, a.Y + b.Y);
    /// <summary>
    /// Subtracts two FVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static FVector2 operator -(FVector2 a, FVector2 b) => new(a.X - b.X, a.Y - b.Y);
    /// <summary>
    /// Multiplies a FVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector2 operator *(FVector2 v, float scalar) => new(v.X * scalar, v.Y * scalar);
    /// <summary>
    /// Multiplies a scalar by a FVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector2 operator *(float scalar, FVector2 v) => v * scalar;
    /// <summary>
    /// Multiplies a FVector2 vector component-wise by another FVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static FVector2 operator *(FVector2 a, FVector2 b) => new(a.X * b.X, a.Y * b.Y);
    /// <summary>
    /// Divides a FVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector2 operator /(FVector2 v, float scalar) => new(v.X / scalar, v.Y / scalar);
    /// <summary>
    /// Divides a scalar by a FVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector2 operator /(float scalar, FVector2 v) => new(scalar / v.X, scalar / v.Y);
    /// <summary>
    /// Divides a FVector2 vector component-wise by another FVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static FVector2 operator /(FVector2 a, FVector2 b) => new(a.X / b.X, a.Y / b.Y);
    /// <summary>
    /// Finds a remainder of FVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static FVector2 operator %(FVector2 v, float scalar) => new(v.X % scalar, v.Y % scalar);
    /// <summary>
    /// Finds a remainder of FVector2 vector component-wise by another FVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static FVector2 operator %(FVector2 a, FVector2 b) => new(a.X % b.X, a.Y % b.Y);
    /// <summary>
    /// Negates a FVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static FVector2 operator -(FVector2 v) => new(-v.X, -v.Y);

    /// <summary>
    /// Checks if two FVector2 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(FVector2 a, FVector2 b) => MathF.Abs(a.X - b.X) < 1e-4f  &&  MathF.Abs(a.Y - b.Y) < 1e-4f ;
    /// <summary>
    /// Checks if two FVector2 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(FVector2 a, FVector2 b) => !(a == b);
    
    public bool Equals(FVector2 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
