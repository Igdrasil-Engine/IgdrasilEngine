
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    




/// <summary>
/// Represents a 4-dimensional vector with components of type double.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DVector4 
{
    /// <summary>
    /// The X component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public double X;
    
    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public double Y;
    
    /// <summary>
    /// The Z component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public double Z;
    
    /// <summary>
    /// The W component of the vector.
    /// </summary>
    [SerializableField, ShowInInspector] public double W;
    

    /// <summary>
    /// Initializes a new instance of the <see cref="DVector4"/> struct.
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
    public DVector4(double x, double y, double z, double w) {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DVector4"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public DVector4(DVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
    }
    
    /// <summary>
        /// Initializes a new instance of the <see cref="DVector4"/> struct by copying int vector.
        /// </summary>
        /// <param name="other">The int vector to copy.</param>
        public DVector4(LVector4 other) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = other.W;
        }
    /// <summary>
    /// Initializes a new instance of the <see cref="DVector4"/> struct from a DVector3 by adding 3 component from parameter.
    /// </summary>
    /// <param name="other">The DVector3 to convert.</param>
    /// <param name="w">The W component of the vector.</param>
    public DVector4(DVector3 other, double w = default) {
        X = other.X;
        Y = other.Y;
        Z = other.Z;
        W = w;
    }
    /// <summary>
    /// Red component of the vector.
    /// </summary>
    public double R => X;
    
    /// <summary>
    /// Green component of the vector.
    /// </summary>
    public double G => Y;
    
    /// <summary>
    /// Blue component of the vector.
    /// </summary>
    public double B => Z;
    
    /// <summary>
    /// Alpha component of the vector.
    /// </summary>
    public double A => W;
    /// <summary>
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public double LengthSquared =>X * X + Y * Y + Z * Z + W * W;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public double Length => System.Math.Sqrt(LengthSquared);
    public DVector4 Normalized =>X == (double)0 && Y == (double)0 && Z == (double)0 && W == (double)0? DVector4.Zero : new DVector4((double)X, (double)Y, (double)Z, (double)W) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static DVector4 Zero => new((double)0, (double)0, (double)0, (double)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static DVector4 One => new((double)1, (double)1, (double)1, (double)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static DVector4 Right => new((double)1, (double)0, (double)0, (double)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static DVector4 Left => new(-(double)1, (double)0, (double)0, (double)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static DVector4 Up => new((double)0, (double)1, (double)0, (double)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static DVector4 Down => new((double)0, -(double)1, (double)0, (double)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Z direction.
    /// </summary>
    /// <returns>A unit vector in the positive Z direction.</returns>
    public static DVector4 Forward => new((double)0, (double)0, (double)1, (double)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative Z direction.
    /// </summary>
    /// <returns>A unit vector in the negative Z direction.</returns>
    public static DVector4 Backward => new((double)0, (double)0, -(double)1, (double)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive W direction.
    /// </summary>
    /// <returns>A unit vector in the positive W direction.</returns>
    public static DVector4 Ana => new((double)0, (double)0, (double)0, (double)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative W direction.
    /// </summary>
    /// <returns>A unit vector in the negative W direction.</returns>
    public static DVector4 Kata => new((double)0, (double)0, (double)0, -(double)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4}, {Z:E4}, {W:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)System.Math.Floor(X * 1e10)) * 1099511628211UL;
            hash = (hash ^ (ulong)System.Math.Floor(Y * 1e10)) * 1099511628211UL;
            hash = (hash ^ (ulong)System.Math.Floor(Z * 1e10)) * 1099511628211UL;
            hash = (hash ^ (ulong)System.Math.Floor(W * 1e10)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static double DistanceSquared(DVector4 a, DVector4 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static double Distance(DVector4 a, DVector4 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static double Dot(DVector4 a, DVector4 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    /// <summary>
    /// Absolute value of a DVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static DVector4 Abs(DVector4 v) => new((double)System.Math.Abs(v.X), (double)System.Math.Abs(v.Y), (double)System.Math.Abs(v.Z), (double)System.Math.Abs(v.W));
    /// <summary>
    /// Returns the minimum components of two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static DVector4 ComponentMin(DVector4 a, DVector4 b) => new((double)System.Math.Min(a.X, b.X), (double)System.Math.Min(a.Y, b.Y), (double)System.Math.Min(a.Z, b.Z), (double)System.Math.Min(a.W, b.W));
    /// <summary>
    /// Returns the maximum components of two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static DVector4 ComponentMax(DVector4 a, DVector4 b) => new((double)System.Math.Max(a.X, b.X), (double)System.Math.Max(a.Y, b.Y), (double)System.Math.Max(a.Z, b.Z), (double)System.Math.Max(a.W, b.W));
    /// <summary>
    /// Returns linearly interpolated vector between two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static DVector4 Lerp(DVector4 a, DVector4 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
    
    /// <summary>
    /// Adds two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static DVector4 operator +(DVector4 a, DVector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    /// <summary>
    /// Subtracts two DVector4 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static DVector4 operator -(DVector4 a, DVector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    /// <summary>
    /// Multiplies a DVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector4 operator *(DVector4 v, double scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar, v.W * scalar);
    /// <summary>
    /// Multiplies a scalar by a DVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector4 operator *(double scalar, DVector4 v) => v * scalar;
    /// <summary>
    /// Multiplies a DVector4 vector component-wise by another DVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static DVector4 operator *(DVector4 a, DVector4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
    /// <summary>
    /// Divides a DVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector4 operator /(DVector4 v, double scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar, v.W / scalar);
    /// <summary>
    /// Divides a scalar by a DVector4 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector4 operator /(double scalar, DVector4 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z, scalar / v.W);
    /// <summary>
    /// Divides a DVector4 vector component-wise by another DVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static DVector4 operator /(DVector4 a, DVector4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
    /// <summary>
    /// Finds a remainder of DVector4 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector4 operator %(DVector4 v, double scalar) => new(v.X % scalar, v.Y % scalar, v.Z % scalar, v.W % scalar);
    /// <summary>
    /// Finds a remainder of DVector4 vector component-wise by another DVector4 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static DVector4 operator %(DVector4 a, DVector4 b) => new(a.X % b.X, a.Y % b.Y, a.Z % b.Z, a.W % b.W);
    /// <summary>
    /// Negates a DVector4 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static DVector4 operator -(DVector4 v) => new(-v.X, -v.Y, -v.Z, -v.W);
    /// <summary>
    /// Converts a <see cref="DVector4"/> to a <see cref="DQuaternion"/>.
    /// </summary>
    /// <param name="v">The vector to convert.</param>
    /// <returns>The converted quaternion.</returns>
    public static implicit operator DQuaternion(DVector4 v) => new(v.X, v.Y, v.Z, v.W);
    
    

    /// <summary>
    /// Checks if two DVector4 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(DVector4 a, DVector4 b) => System.Math.Abs(a.X - b.X) < 1e-10  &&  System.Math.Abs(a.Y - b.Y) < 1e-10  &&  System.Math.Abs(a.Z - b.Z) < 1e-10  &&  System.Math.Abs(a.W - b.W) < 1e-10 ;
    /// <summary>
    /// Checks if two DVector4 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(DVector4 a, DVector4 b) => !(a == b);
    
    public bool Equals(DVector4 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
