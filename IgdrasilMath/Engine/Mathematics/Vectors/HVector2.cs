
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 2-dimensional vector with components of type Half.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct HVector2 
{
    /// <summary>
    /// The X component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public Half X;
    
    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public Half Y;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="HVector2"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    public HVector2(Half x, Half y) {
        X = x;
        Y = y;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector2"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public HVector2(HVector2 other) {
        X = other.X;
        Y = other.Y;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector2"/> struct from a HVector3 by dropping extra components.
    /// </summary>
    /// <param name="other">The HVector3 to convert.</param>
    public HVector2(HVector3 other) {
        X = other.X;
        Y = other.Y;
    }
    /// <summary>
    /// Red component of the vector.
    /// </summary>
    public Half R => X;
    
    /// <summary>
    /// Green component of the vector.
    /// </summary>
    public Half G => Y;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public Half LengthSquared =>X * X + Y * Y;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public Half Length => Half.Sqrt(LengthSquared);
    public HVector2 Normalized =>X == (Half)0 && Y == (Half)0? HVector2.Zero : new HVector2((Half)X, (Half)Y) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static HVector2 Zero => new((Half)0, (Half)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static HVector2 One => new((Half)1, (Half)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static HVector2 Right => new((Half)1, (Half)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static HVector2 Left => new(-(Half)1, (Half)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static HVector2 Up => new((Half)0, (Half)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static HVector2 Down => new((Half)0, -(Half)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)Half.Floor(X * (Half)1e1)) * 1099511628211UL;
            hash = (hash ^ (ulong)Half.Floor(Y * (Half)1e1)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static Half DistanceSquared(HVector2 a, HVector2 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static Half Distance(HVector2 a, HVector2 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static Half Dot(HVector2 a, HVector2 b) =>a.X * b.X + a.Y * b.Y;
    /// <summary>
    /// Calculates the cross product (as a scalar) of two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The cross product (as a scalar) of the two vectors.</returns>
    public static Half Cross(HVector2 a, HVector2 b) {
        return a.X * b.Y - a.Y * b.X;
    }
    
    /// <summary>
    /// Absolute value of a HVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static HVector2 Abs(HVector2 v) => new((Half)Half.Abs(v.X), (Half)Half.Abs(v.Y));
    /// <summary>
    /// Returns the minimum components of two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static HVector2 ComponentMin(HVector2 a, HVector2 b) => new((Half)Half.Min(a.X, b.X), (Half)Half.Min(a.Y, b.Y));
    /// <summary>
    /// Returns the maximum components of two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static HVector2 ComponentMax(HVector2 a, HVector2 b) => new((Half)Half.Max(a.X, b.X), (Half)Half.Max(a.Y, b.Y));
    /// <summary>
    /// Returns linearly interpolated vector between two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static HVector2 Lerp(HVector2 a, HVector2 b, Half t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));
    
    /// <summary>
    /// Adds two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static HVector2 operator +(HVector2 a, HVector2 b) => new(a.X + b.X, a.Y + b.Y);
    /// <summary>
    /// Subtracts two HVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static HVector2 operator -(HVector2 a, HVector2 b) => new(a.X - b.X, a.Y - b.Y);
    /// <summary>
    /// Multiplies a HVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector2 operator *(HVector2 v, Half scalar) => new(v.X * scalar, v.Y * scalar);
    /// <summary>
    /// Multiplies a scalar by a HVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector2 operator *(Half scalar, HVector2 v) => v * scalar;
    /// <summary>
    /// Multiplies a HVector2 vector component-wise by another HVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static HVector2 operator *(HVector2 a, HVector2 b) => new(a.X * b.X, a.Y * b.Y);
    /// <summary>
    /// Divides a HVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector2 operator /(HVector2 v, Half scalar) => new(v.X / scalar, v.Y / scalar);
    /// <summary>
    /// Divides a scalar by a HVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector2 operator /(Half scalar, HVector2 v) => new(scalar / v.X, scalar / v.Y);
    /// <summary>
    /// Divides a HVector2 vector component-wise by another HVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static HVector2 operator /(HVector2 a, HVector2 b) => new(a.X / b.X, a.Y / b.Y);
    /// <summary>
    /// Finds a remainder of HVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector2 operator %(HVector2 v, Half scalar) => new(v.X % scalar, v.Y % scalar);
    /// <summary>
    /// Finds a remainder of HVector2 vector component-wise by another HVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static HVector2 operator %(HVector2 a, HVector2 b) => new(a.X % b.X, a.Y % b.Y);
    /// <summary>
    /// Negates a HVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static HVector2 operator -(HVector2 v) => new(-v.X, -v.Y);

    /// <summary>
    /// Checks if two HVector2 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(HVector2 a, HVector2 b) => a.X == b.X  &&  a.Y == b.Y ;
    /// <summary>
    /// Checks if two HVector2 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(HVector2 a, HVector2 b) => !(a == b);
    
    public bool Equals(HVector2 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
