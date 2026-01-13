
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    
/// <summary>
/// Represents a 3-dimensional vector with components of file.type double.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DVector3 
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
        /// Initializes a new instance of the <see cref="DVector3"/> struct.
        /// 
        /// <param name="x">The X component of the vector.</param>
        /// 
        /// <param name="y">The Y component of the vector.</param>
        /// 
        /// <param name="z">The Z component of the vector.</param>
        /// 
        /// </summary>
        public DVector3(double x, double y, double z) {
            X = x;
            Y = y;
            Z = z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DVector3"/> struct by copying another vector.
        /// <param name="other">The vector to copy.</param>
        /// </summary>
        public DVector3(DVector3 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DVector3"/> struct from a DVector4 by dropping extra components.
        /// <param name="other">The DVector4 to convert.</param>
        /// </summary>
        public DVector3(DVector4 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="DVector3"/> struct from a DVector2 by adding Z component from parameter.
        /// <param name="other">The DVector2 to convert.</param>
        /// <param name="z">The Z component of the vector.</param>
        /// </summary>
        public DVector3(DVector2 other, double z = 0) {
            X = other.X;
            Y = other.Y;
            Z = z;
        }
        
        /// <summary>
        /// Red component of the vector.
        /// </summary>
        public double Red => X;
        
        /// <summary>
        /// Green component of the vector.
        /// </summary>
        public double Green => Y;
        
        /// <summary>
        /// Blue component of the vector.
        /// </summary>
        public double Blue => Z;
        /// <summary>
        /// Returns squared length of the vector.
        /// <returns>The squared length of the vector.</returns>
        /// </summary>
        public double LengthSquared =>X * X + Y * Y + Z * Z;
        /// <summary>
        /// Returns length of the vector.
        /// <returns>The length of the vector.</returns>
        /// </summary>
        public double Length => System.Math.Sqrt(LengthSquared);
        public DVector3 Normalized =>X == 0 && Y == 0 && Z == 0? DVector3.Zero : new DVector3(X, Y, Z) / Length;

        /// <summary>
        /// Returns a vector with all components set to zero.
        /// <returns>A zero vector.</returns>
        /// </summary>
        public static DVector3 Zero => new((double)0, (double)0, (double)0);
        /// <summary>
        /// Returns a vector with all components set to one.
        /// <returns>A one vector.</returns>
        /// </summary>
        public static DVector3 One => new((double)1, (double)1, (double)1);

        /// <summary>
        /// Returns a unit vector pointing in the positive X direction.
        /// <returns>A unit vector in the positive X direction.</returns>
        /// </summary>
        public static DVector3 Right => new((double)1, (double)0, (double)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative X direction.
        /// <returns>A unit vector in the negative X direction.</returns>
        /// </summary>
        public static DVector3 Left => new((double)-1, (double)0, (double)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Y direction.
        /// <returns>A unit vector in the positive Y direction.</returns>
        /// </summary>
        public static DVector3 Up => new((double)0, (double)1, (double)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative Y direction.
        /// <returns>A unit vector in the negative Y direction.</returns>
        /// </summary>
        public static DVector3 Down => new((double)0, (double)-1, (double)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Z direction.
        /// <returns>A unit vector in the positive Z direction.</returns>
        /// </summary>
        public static DVector3 Forward => new((double)0, (double)0, (double)1);
        /// <summary>
        /// Returns a unit vector pointing in the negative Z direction.
        /// <returns>A unit vector in the negative Z direction.</returns>
        /// </summary>
        public static DVector3 Backward => new((double)0, (double)0, (double)-1);


        public override string ToString() {
            return $"({X:E4}, {Y:E4}, {Z:E4})";
        }
        public override bool Equals(object? obj) {
            if (obj is not DVector3 other) return false;
            return X == other.X && Y == other.Y && Z == other.Z;
        }
        public override int GetHashCode() {
            return HashCode.Combine(X, Y, Z);
        }
        
        /// <summary>
        /// Calculates the squared distance between two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The squared distance between the two vectors.</returns>
        /// </summary>
        public static double DistanceSquared(DVector3 a, DVector3 b) => (a - b).LengthSquared;
        
        /// <summary>
        /// Calculates the distance between two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The distance between the two vectors.</returns>
        /// </summary>
        public static double Distance(DVector3 a, DVector3 b) => (a - b).Length;

        /// <summary>
        /// Calculates the dot product of two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The dot product of the two vectors.</returns>
        /// </summary>
        public static double Dot(DVector3 a, DVector3 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        /// <summary>
        /// Calculates the cross product of two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The cross product of the two vectors.</returns>
        /// </summary>
        public static DVector3 Cross(DVector3 a, DVector3 b) {
            return new DVector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }


        /// <summary>
        /// Absolute value of a DVector3 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The vector with absolute component values.</returns>
        /// </summary>
        public static DVector3 Abs(DVector3 v) => new((double)System.Math.Abs(v.X), (double)System.Math.Abs(v.Y), (double)System.Math.Abs(v.Z));
        /// <summary>
        /// Returns the minimum components of two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the minimum components.</returns>
        /// </summary>
        public static DVector3 ComponentMin(DVector3 a, DVector3 b) => new((double)System.Math.Min(a.X, b.X), (double)System.Math.Min(a.Y, b.Y), (double)System.Math.Min(a.Z, b.Z));
        /// <summary>
        /// Returns the maximum components of two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the maximum components.</returns>
        /// </summary>
        public static DVector3 ComponentMax(DVector3 a, DVector3 b) => new((double)System.Math.Max(a.X, b.X), (double)System.Math.Max(a.Y, b.Y), (double)System.Math.Max(a.Z, b.Z));
        /// <summary>
        /// Returns linearly interpolated vector between two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
        /// <returns>The interpolated vector.</returns>
        /// </summary>
        public static DVector3 Lerp(DVector3 a, DVector3 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t));
        
        /// <summary>
        /// Adds two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The sum of the two vectors.</returns>
        /// </summary>
        public static DVector3 operator +(DVector3 a, DVector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        /// <summary>
        /// Subtracts two DVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The difference of the two vectors.</returns>
        /// </summary>
        public static DVector3 operator -(DVector3 a, DVector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        /// <summary>
        /// Multiplies a DVector3 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector3 operator *(DVector3 v, double scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar);
        /// <summary>
        /// Multiplies a scalar by a DVector3 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector3 operator *(double scalar, DVector3 v) => v * scalar;
        /// <summary>
        /// Multiplies a DVector3 vector component-wise by another DVector3 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise multiplied vector.</returns>
        /// </summary>
        public static DVector3 operator *(DVector3 a, DVector3 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        /// <summary>
        /// Divides a DVector3 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector3 operator /(DVector3 v, double scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar);
        /// <summary>
        /// Divides a scalar by a DVector3 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector3 operator /(double scalar, DVector3 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z);
        /// <summary>
        /// Divides a DVector3 vector component-wise by another DVector3 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise divided vector.</returns>
        /// </summary>
        public static DVector3 operator /(DVector3 a, DVector3 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
        /// <summary>
        /// Negates a DVector3 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The negated vector.</returns>
        /// </summary>
        public static DVector3 operator -(DVector3 v) => new(-v.X, -v.Y, -v.Z);
        
}
