
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;


namespace IgdrasilEngine.Engine.Mathematics.Vectors;
    




/// <summary>
/// Represents a 4-dimensional vector with components of type Half.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct HVector4 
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
    /// The W component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public Half W;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="HVector4"/> struct.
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
    public HVector4(Half x, Half y, Half z, Half w) {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector4"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public HVector4(HVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="HVector4"/> struct from a HVector3 by adding 3 component from parameter.
    /// </summary>
    /// <param name="other">The HVector3 to convert.</param>
    /// <param name="w">The W component of the vector.</param>
    public HVector4(HVector3 other, Half w = default) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = w;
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
    /// Alpha component of the vector.
    /// </summary>
    public Half A => W;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public Half LengthSquared =>X * X + Y * Y + Z * Z + W * W;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public Half Length => Half.Sqrt(LengthSquared);
    public HVector4 Normalized =>X == (Half)0 && Y == (Half)0 && Z == (Half)0 && W == (Half)0? HVector4.Zero : new HVector4((Half)X, (Half)Y, (Half)Z, (Half)W) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static HVector4 Zero => new((Half)0, (Half)0, (Half)0, (Half)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static HVector4 One => new((Half)1, (Half)1, (Half)1, (Half)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static HVector4 Right => new((Half)1, (Half)0, (Half)0, (Half)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static HVector4 Left => new(-(Half)1, (Half)0, (Half)0, (Half)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static HVector4 Up => new((Half)0, (Half)1, (Half)0, (Half)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static HVector4 Down => new((Half)0, -(Half)1, (Half)0, (Half)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static HVector4 Forward => new((Half)0, (Half)0, (Half)1, (Half)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static HVector4 Backward => new((Half)0, (Half)0, -(Half)1, (Half)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive W direction.
    /// </summary>
    /// <returns>A unit vector in the positive W direction.</returns>
    public static HVector4 Ana => new((Half)0, (Half)0, (Half)0, (Half)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative W direction.
    /// </summary>
    /// <returns>A unit vector in the negative W direction.</returns>
    public static HVector4 Kata => new((Half)0, (Half)0, (Half)0, -(Half)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4}, {Z:E4}, {W:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)Half.Floor(X * (Half)1e1)) * 1099511628211UL;
            hash = (hash ^ (ulong)Half.Floor(Y * (Half)1e1)) * 1099511628211UL;
            hash = (hash ^ (ulong)Half.Floor(Z * (Half)1e1)) * 1099511628211UL;
            hash = (hash ^ (ulong)Half.Floor(W * (Half)1e1)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static Half DistanceSquared(HVector4 a, HVector4 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static Half Distance(HVector4 a, HVector4 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static Half Dot(HVector4 a, HVector4 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    /// <summary>
    /// Absolute value of a HVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static HVector4 Abs(HVector4 v) => new((Half)Half.Abs(v.X), (Half)Half.Abs(v.Y), (Half)Half.Abs(v.Z), (Half)Half.Abs(v.W));
    /// <summary>
    /// Returns the minimum components of two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static HVector4 ComponentMin(HVector4 a, HVector4 b) => new((Half)Half.Min(a.X, b.X), (Half)Half.Min(a.Y, b.Y), (Half)Half.Min(a.Z, b.Z), (Half)Half.Min(a.W, b.W));
    /// <summary>
    /// Returns the maximum components of two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static HVector4 ComponentMax(HVector4 a, HVector4 b) => new((Half)Half.Max(a.X, b.X), (Half)Half.Max(a.Y, b.Y), (Half)Half.Max(a.Z, b.Z), (Half)Half.Max(a.W, b.W));
    /// <summary>
    /// Returns linearly interpolated vector between two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static HVector4 Lerp(HVector4 a, HVector4 b, Half t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
    
    /// <summary>
    /// Adds two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static HVector4 operator +(HVector4 a, HVector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    /// <summary>
    /// Subtracts two HVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static HVector4 operator -(HVector4 a, HVector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    /// <summary>
    /// Multiplies a HVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector4 operator *(HVector4 v, Half scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar, v.W * scalar);
    /// <summary>
    /// Multiplies a scalar by a HVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector4 operator *(Half scalar, HVector4 v) => v * scalar;
    /// <summary>
    /// Multiplies a HVector4 vector component-wise by another HVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static HVector4 operator *(HVector4 a, HVector4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
    /// <summary>
    /// Divides a HVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector4 operator /(HVector4 v, Half scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar, v.W / scalar);
    /// <summary>
    /// Divides a scalar by a HVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector4 operator /(Half scalar, HVector4 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z, scalar / v.W);
    /// <summary>
    /// Divides a HVector4 vector component-wise by another HVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static HVector4 operator /(HVector4 a, HVector4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
    /// <summary>
    /// Finds a remainder of HVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static HVector4 operator %(HVector4 v, Half scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar, v.W % scalar);
    /// <summary>
    /// Finds a remainder of HVector4 vector component-wise by another HVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static HVector4 operator %(HVector4 a, HVector4 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z, a.W % b.W);
    /// <summary>
    /// Negates a HVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static HVector4 operator -(HVector4 v) => new(-v.X, -v.Y, -v.Z, -v.W);

    /// <summary>
    /// Checks if two HVector4 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(HVector4 a, HVector4 b) => a.X == b.X  &&  a.Y == b.Y  &&  a.Z == b.Z  &&  a.W == b.W ;
    /// <summary>
    /// Checks if two HVector4 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(HVector4 a, HVector4 b) => !(a == b);
    
    public bool Equals(HVector4 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
