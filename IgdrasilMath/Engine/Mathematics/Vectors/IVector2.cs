
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 2-dimensional vector with components of type int.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct IVector2 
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
    /// Initializes a new instance of the <see cref="IVector2"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    public IVector2(int x, int y) {
        X = x;
        Y = y;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="IVector2"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public IVector2(IVector2 other) {
        X = other.X;
        Y = other.Y;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="IVector2"/> struct from a IVector3 by dropping extra components.
    /// </summary>
    /// <param name="other">The IVector3 to convert.</param>
    public IVector2(IVector3 other) {
        X = other.X;
        Y = other.Y;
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
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public int LengthSquared =>X * X + Y * Y;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public float Length => MathF.Sqrt(LengthSquared);
    public FVector2 Normalized =>X == (int)0 && Y == (int)0? FVector2.Zero : new FVector2((float)X, (float)Y) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static IVector2 Zero => new((int)0, (int)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static IVector2 One => new((int)1, (int)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static IVector2 Right => new((int)1, (int)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static IVector2 Left => new(-(int)1, (int)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static IVector2 Up => new((int)0, (int)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static IVector2 Down => new((int)0, -(int)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)X) * 1099511628211UL;
            hash = (hash ^ (ulong)Y) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static int DistanceSquared(IVector2 a, IVector2 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static float Distance(IVector2 a, IVector2 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static int Dot(IVector2 a, IVector2 b) =>a.X * b.X + a.Y * b.Y;
    /// <summary>
    /// Calculates the cross product (as a scalar) of two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The cross product (as a scalar) of the two vectors.</returns>
    public static int Cross(IVector2 a, IVector2 b) {
        return a.X * b.Y - a.Y * b.X;
    }
    
    /// <summary>
    /// Absolute value of a IVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static IVector2 Abs(IVector2 v) => new((int)MathF.Abs(v.X), (int)MathF.Abs(v.Y));
    /// <summary>
    /// Returns the minimum components of two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static IVector2 ComponentMin(IVector2 a, IVector2 b) => new((int)MathF.Min(a.X, b.X), (int)MathF.Min(a.Y, b.Y));
    /// <summary>
    /// Returns the maximum components of two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static IVector2 ComponentMax(IVector2 a, IVector2 b) => new((int)MathF.Max(a.X, b.X), (int)MathF.Max(a.Y, b.Y));
    /// <summary>
    /// Returns linearly interpolated vector between two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static FVector2 Lerp(IVector2 a, IVector2 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));
    
    /// <summary>
    /// Adds two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static IVector2 operator +(IVector2 a, IVector2 b) => new(a.X + b.X, a.Y + b.Y);
    /// <summary>
    /// Subtracts two IVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static IVector2 operator -(IVector2 a, IVector2 b) => new(a.X - b.X, a.Y - b.Y);
    /// <summary>
    /// Multiplies a IVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector2 operator *(IVector2 v, int scalar) => new(v.X * scalar, v.Y * scalar);
    /// <summary>
    /// Multiplies a scalar by a IVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector2 operator *(int scalar, IVector2 v) => v * scalar;
    /// <summary>
    /// Multiplies a IVector2 vector component-wise by another IVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static IVector2 operator *(IVector2 a, IVector2 b) => new(a.X * b.X, a.Y * b.Y);
    /// <summary>
    /// Divides a IVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector2 operator /(IVector2 v, int scalar) => new(v.X / scalar, v.Y / scalar);
    /// <summary>
    /// Divides a scalar by a IVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector2 operator /(int scalar, IVector2 v) => new(scalar / v.X, scalar / v.Y);
    /// <summary>
    /// Divides a IVector2 vector component-wise by another IVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static IVector2 operator /(IVector2 a, IVector2 b) => new(a.X / b.X, a.Y / b.Y);
    /// <summary>
    /// Finds a remainder of IVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static IVector2 operator %(IVector2 v, int scalar) => new(v.X % scalar, v.Y % scalar);
    /// <summary>
    /// Finds a remainder of IVector2 vector component-wise by another IVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static IVector2 operator %(IVector2 a, IVector2 b) => new(a.X % b.X, a.Y % b.Y);
    /// <summary>
    /// Negates a IVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static IVector2 operator -(IVector2 v) => new(-v.X, -v.Y);

    /// <summary>
    /// Checks if two IVector2 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(IVector2 a, IVector2 b) => a.X == b.X  &&  a.Y == b.Y ;
    /// <summary>
    /// Checks if two IVector2 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(IVector2 a, IVector2 b) => !(a == b);
    
    public bool Equals(IVector2 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
