
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    




/// <summary>
/// Represents a 2-dimensional vector with components of type double.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DVector2 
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
    /// Initializes a new instance of the <see cref="DVector2"/> struct.
    /// </summary>
    /// 
    /// <param name="x">The X component of the vector.</param>
    /// 
    /// <param name="y">The Y component of the vector.</param>
    /// 
    public DVector2(double x, double y) {
        X = x;
        Y = y;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DVector2"/> struct by copying another vector.
    /// </summary>
    /// <param name="other">The vector to copy.</param>
    public DVector2(DVector2 other) {
        X = other.X;
        Y = other.Y;
    }
    
    /// <summary>
        /// Initializes a new instance of the <see cref="DVector2"/> struct by copying int vector.
        /// </summary>
        /// <param name="other">The int vector to copy.</param>
        public DVector2(LVector2 other) {
        X = other.X;
        Y = other.Y;
        }
    /// <summary>
    /// Initializes a new instance of the <see cref="DVector2"/> struct from a DVector3 by dropping extra components.
    /// </summary>
    /// <param name="other">The DVector3 to convert.</param>
    public DVector2(DVector3 other) {
        X = other.X;
        Y = other.Y;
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
    /// Returns squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    public double LengthSquared =>X * X + Y * Y;
    /// <summary>
    /// Returns length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    public double Length => System.Math.Sqrt(LengthSquared);
    public DVector2 Normalized =>X == (double)0 && Y == (double)0? DVector2.Zero : new DVector2((double)X, (double)Y) / Length;
    
    /// <summary>
    /// Returns a vector with all components set to zero.
    /// </summary>
    /// <returns>A zero vector.</returns>
    public static DVector2 Zero => new((double)0, (double)0);
    /// <summary>
    /// Returns a vector with all components set to one.
    /// </summary>
    /// <returns>A one vector.</returns>
    public static DVector2 One => new((double)1, (double)1);
    /// <summary>
    /// Returns a unit vector pointing in the positive X direction.
    /// </summary>
    /// <returns>A unit vector in the positive X direction.</returns>
    public static DVector2 Right => new((double)1, (double)0);
    /// <summary>
    /// Returns a unit vector pointing in the negative X direction.
    /// </summary>
    /// <returns>A unit vector in the negative X direction.</returns>
    public static DVector2 Left => new(-(double)1, (double)0);
    
    /// <summary>
    /// Returns a unit vector pointing in the positive Y direction.
    /// </summary>
    /// <returns>A unit vector in the positive Y direction.</returns>
    public static DVector2 Up => new((double)0, (double)1);
    /// <summary>
    /// Returns a unit vector pointing in the negative Y direction.
    /// </summary>
    /// <returns>A unit vector in the negative Y direction.</returns>
    public static DVector2 Down => new((double)0, -(double)1);
    

    public override string ToString() {
        return $"({X:E4}, {Y:E4})";
    }
    
    public ulong GetHash() 
    {
        unchecked
        {
            var hash = 1469598103934665603UL;
            hash = (hash ^ (ulong)System.Math.Floor(X * 1e10)) * 1099511628211UL;
            hash = (hash ^ (ulong)System.Math.Floor(Y * 1e10)) * 1099511628211UL;
            return hash;
        }
    }

    public override int GetHashCode() => (int) GetHash();
    
    /// <summary>
    /// Calculates the squared distance between two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The squared distance between the two vectors.</returns>
    public static double DistanceSquared(DVector2 a, DVector2 b) => (a - b).LengthSquared;
    
    /// <summary>
    /// Calculates the distance between two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The distance between the two vectors.</returns>
    public static double Distance(DVector2 a, DVector2 b) => (a - b).Length;

    /// <summary>
    /// Calculates the dot product of two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The dot product of the two vectors.</returns>
    public static double Dot(DVector2 a, DVector2 b) =>a.X * b.X + a.Y * b.Y;
    /// <summary>
    /// Calculates the cross product (as a scalar) of two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The cross product (as a scalar) of the two vectors.</returns>
    public static double Cross(DVector2 a, DVector2 b) {
        return a.X * b.Y - a.Y * b.X;
    }
    
    /// <summary>
    /// Absolute value of a DVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The vector with absolute component values.</returns>
    public static DVector2 Abs(DVector2 v) => new((double)System.Math.Abs(v.X), (double)System.Math.Abs(v.Y));
    /// <summary>
    /// Returns the minimum components of two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the minimum components.</returns>
    public static DVector2 ComponentMin(DVector2 a, DVector2 b) => new((double)System.Math.Min(a.X, b.X), (double)System.Math.Min(a.Y, b.Y));
    /// <summary>
    /// Returns the maximum components of two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The vector with the maximum components.</returns>
    public static DVector2 ComponentMax(DVector2 a, DVector2 b) => new((double)System.Math.Max(a.X, b.X), (double)System.Math.Max(a.Y, b.Y));
    /// <summary>
    /// Returns linearly interpolated vector between two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
    /// <returns>The interpolated vector.</returns>
    public static DVector2 Lerp(DVector2 a, DVector2 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));
    
    /// <summary>
    /// Adds two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static DVector2 operator +(DVector2 a, DVector2 b) => new(a.X + b.X, a.Y + b.Y);
    /// <summary>
    /// Subtracts two DVector2 vectors.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static DVector2 operator -(DVector2 a, DVector2 b) => new(a.X - b.X, a.Y - b.Y);
    /// <summary>
    /// Multiplies a DVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector2 operator *(DVector2 v, double scalar) => new(v.X * scalar, v.Y * scalar);
    /// <summary>
    /// Multiplies a scalar by a DVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector2 operator *(double scalar, DVector2 v) => v * scalar;
    /// <summary>
    /// Multiplies a DVector2 vector component-wise by another DVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise multiplied vector.</returns>
    public static DVector2 operator *(DVector2 a, DVector2 b) => new(a.X * b.X, a.Y * b.Y);
    /// <summary>
    /// Divides a DVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector2 operator /(DVector2 v, double scalar) => new(v.X / scalar, v.Y / scalar);
    /// <summary>
    /// Divides a scalar by a DVector2 vector.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <param name="v">The vector.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector2 operator /(double scalar, DVector2 v) => new(scalar / v.X, scalar / v.Y);
    /// <summary>
    /// Divides a DVector2 vector component-wise by another DVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static DVector2 operator /(DVector2 a, DVector2 b) => new(a.X / b.X, a.Y / b.Y);
    /// <summary>
    /// Finds a remainder of DVector2 vector by a scalar.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The scaled vector.</returns>
    public static DVector2 operator %(DVector2 v, double scalar) => new(v.X % scalar, v.Y % scalar);
    /// <summary>
    /// Finds a remainder of DVector2 vector component-wise by another DVector2 vector.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>The component-wise divided vector.</returns>
    public static DVector2 operator %(DVector2 a, DVector2 b) => new(a.X % b.X, a.Y % b.Y);
    /// <summary>
    /// Negates a DVector2 vector.
    /// </summary>
    /// <param name="v">The vector.</param>
    /// <returns>The negated vector.</returns>
    public static DVector2 operator -(DVector2 v) => new(-v.X, -v.Y);

    /// <summary>
    /// Checks if two DVector2 vectors are equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are equal, false otherwise.</returns>
    public static bool operator ==(DVector2 a, DVector2 b) => System.Math.Abs(a.X - b.X) < 1e-10  &&  System.Math.Abs(a.Y - b.Y) < 1e-10 ;
    /// <summary>
    /// Checks if two DVector2 vectors are not equal.
    /// </summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector.</param>
    /// <returns>True if the vectors are not equal, false otherwise.</returns>
    public static bool operator !=(DVector2 a, DVector2 b) => !(a == b);
    
    public bool Equals(DVector2 other) => this == other;
    public override bool Equals(object? obj) => obj is FVector2 other && Equals(other);
}
