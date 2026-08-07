
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 3-dimensional vector with components of type Half.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct HVector3 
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
    /// The Z component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public Half Z;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="HVector3"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    /// <param name="z">The Z component of the vector.</param>
    /// 
    public HVector3(Half x, Half y, Half z) {
        X = x;
        Y = y;
        Z = z;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector3"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public HVector3(HVector3 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector3"/> struct from a HVector4 by dropping extra components.
    /// </summary>
    /// <param name="other">The HVector4 to convert.</param>
    public HVector3(HVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector3"/> struct from a HVector2 by adding 2 component from parameter.
    /// </summary>
    /// <param name="other">The HVector2 to convert.</param>
    /// <param name="z">The Z component of the vector.</param>
    public HVector3(HVector2 other, Half z = default) {
        X = other.X;
        Y = other.Y;
        Z = z;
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
    /// Blue component of the vector.
    /// </summary>
    public Half B => Z;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public Half LengthSquared =>X * X + Y * Y + Z * Z;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public Half Length => Half.Sqrt(LengthSquared);
    public HVector3 Normalized =>X == (Half)0 && Y == (Half)0 && Z == (Half)0? HVector3.Zero : new HVector3((Half)X, (Half)Y, (Half)Z) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static HVector3 Zero => new((Half)0, (Half)0, (Half)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static HVector3 One => new((Half)1, (Half)1, (Half)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static HVector3 Right => new((Half)1, (Half)0, (Half)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static HVector3 Left => new(-(Half)1, (Half)0, (Half)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static HVector3 Up => new((Half)0, (Half)1, (Half)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static HVector3 Down => new((Half)0, -(Half)1, (Half)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static HVector3 Forward => new((Half)0, (Half)0, (Half)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static HVector3 Backward => new((Half)0, (Half)0, -(Half)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4}, {Z:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)Half.Floor(X * (Half)1e1)) * 1099511628211UL;
            hash = (hash ^ (ulong)Half.Floor(Y * (Half)1e1)) * 1099511628211UL;
            hash = (hash ^ (ulong)Half.Floor(Z * (Half)1e1)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static Half DistanceSquared(HVector3 a, HVector3 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static Half Distance(HVector3 a, HVector3 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static Half Dot(HVector3 a, HVector3 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    /// <summary>
    /// Calculates the cross product of two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The cross product of the two vectors.</returns>
    public static HVector3 Cross(HVector3 a, HVector3 b) {
        return new HVector3(
            a.Y * b.Z - a.Z * b.Y,
            a.Z * b.X - a.X * b.Z,
            a.X * b.Y - a.Y * b.X
        );
    }
    
    /// <summary>
    /// Absolute value of a HVector3 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static HVector3 Abs(HVector3 v) => new((Half)Half.Abs(v.X), (Half)Half.Abs(v.Y), (Half)Half.Abs(v.Z));
    /// <summary>
    /// Returns the minimum components of two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static HVector3 ComponentMin(HVector3 a, HVector3 b) => new((Half)Half.Min(a.X, b.X), (Half)Half.Min(a.Y, b.Y), (Half)Half.Min(a.Z, b.Z));
    /// <summary>
    /// Returns the maximum components of two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static HVector3 ComponentMax(HVector3 a, HVector3 b) => new((Half)Half.Max(a.X, b.X), (Half)Half.Max(a.Y, b.Y), (Half)Half.Max(a.Z, b.Z));
    /// <summary>
    /// Returns linearly interpolated vector between two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static HVector3 Lerp(HVector3 a, HVector3 b, Half t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t));
    
    /// <summary>
    /// Adds two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static HVector3 operator +(HVector3 a, HVector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    /// <summary>
    /// Subtracts two HVector3 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static HVector3 operator -(HVector3 a, HVector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    /// <summary>
    /// Multiplies a HVector3 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector3 operator *(HVector3 v, Half scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar);
    /// <summary>
    /// Multiplies a scalar by a HVector3 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector3 operator *(Half scalar, HVector3 v) => v * scalar;
    /// <summary>
    /// Multiplies a HVector3 vector component-wise by another HVector3 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static HVector3 operator *(HVector3 a, HVector3 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
    /// <summary>
    /// Divides a HVector3 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector3 operator /(HVector3 v, Half scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar);
    /// <summary>
    /// Divides a scalar by a HVector3 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector3 operator /(Half scalar, HVector3 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z);
    /// <summary>
    /// Divides a HVector3 vector component-wise by another HVector3 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static HVector3 operator /(HVector3 a, HVector3 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
    /// <summary>
    /// Finds a remainder of HVector3 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector3 operator %(HVector3 v, Half scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar);
    /// <summary>
    /// Finds a remainder of HVector3 vector component-wise by another HVector3 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static HVector3 operator %(HVector3 a, HVector3 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z);
    /// <summary>
    /// Negates a HVector3 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static HVector3 operator -(HVector3 v) => new(-v.X, -v.Y, -v.Z);

    /// <summary>
    /// Checks if two HVector3 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(HVector3 a, HVector3 b) => a.X == b.X  &&  a.Y == b.Y  &&  a.Z == b.Z ;
    /// <summary>
    /// Checks if two HVector3 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(HVector3 a, HVector3 b) => !(a == b);
    
    public bool Equals(HVector3 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
