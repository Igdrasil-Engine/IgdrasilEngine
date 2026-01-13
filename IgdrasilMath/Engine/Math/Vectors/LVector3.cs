
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    
/// <summary>
/// Represents a 3-dimensional vector with components of file.type long.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct LVector3 
{

        /// <summary>
        /// The X component of the vector.
        /// </summary>
        [SerializableField, ShowInInspector] public long X;

        /// <summary>
        /// The Y component of the vector.
        /// </summary>
        [SerializableField, ShowInInspector] public long Y;

        /// <summary>
        /// The Z component of the vector.
        /// </summary>
        [SerializableField, ShowInInspector] public long Z;


        /// <summary>
        /// Initializes a new instance of the <see cref="LVector3"/> struct.
        /// 
        /// <param name="x">The X component of the vector.</param>
        /// 
        /// <param name="y">The Y component of the vector.</param>
        /// 
        /// <param name="z">The Z component of the vector.</param>
        /// 
        /// </summary>
        public LVector3(long x, long y, long z) {
            X = x;
            Y = y;
            Z = z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="LVector3"/> struct by copying another vector.
        /// <param name="other">The vector to copy.</param>
        /// </summary>
        public LVector3(LVector3 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="LVector3"/> struct from a LVector4 by dropping extra components.
        /// <param name="other">The LVector4 to convert.</param>
        /// </summary>
        public LVector3(LVector4 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="LVector3"/> struct from a LVector2 by adding Z component from parameter.
        /// <param name="other">The LVector2 to convert.</param>
        /// <param name="z">The Z component of the vector.</param>
        /// </summary>
        public LVector3(LVector2 other, long z = 0) {
            X = other.X;
            Y = other.Y;
            Z = z;
        }
        /// <summary>
        /// Returns squared length of the vector.
        /// <returns>The squared length of the vector.</returns>
        /// </summary>
        public long LengthSquared =>X * X + Y * Y + Z * Z;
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
        public static LVector3 Zero => new((long)0, (long)0, (long)0);
        /// <summary>
        /// Returns a vector with all components set to one.
        /// <returns>A one vector.</returns>
        /// </summary>
        public static LVector3 One => new((long)1, (long)1, (long)1);

        /// <summary>
        /// Returns a unit vector pointing in the positive X direction.
        /// <returns>A unit vector in the positive X direction.</returns>
        /// </summary>
        public static LVector3 Right => new((long)1, (long)0, (long)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative X direction.
        /// <returns>A unit vector in the negative X direction.</returns>
        /// </summary>
        public static LVector3 Left => new((long)-1, (long)0, (long)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Y direction.
        /// <returns>A unit vector in the positive Y direction.</returns>
        /// </summary>
        public static LVector3 Up => new((long)0, (long)1, (long)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative Y direction.
        /// <returns>A unit vector in the negative Y direction.</returns>
        /// </summary>
        public static LVector3 Down => new((long)0, (long)-1, (long)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Z direction.
        /// <returns>A unit vector in the positive Z direction.</returns>
        /// </summary>
        public static LVector3 Forward => new((long)0, (long)0, (long)1);
        /// <summary>
        /// Returns a unit vector pointing in the negative Z direction.
        /// <returns>A unit vector in the negative Z direction.</returns>
        /// </summary>
        public static LVector3 Backward => new((long)0, (long)0, (long)-1);


        public override string ToString() {
            return $"({X:E4}, {Y:E4}, {Z:E4})";
        }
        public override bool Equals(object? obj) {
            if (obj is not LVector3 other) return false;
            return X == other.X && Y == other.Y && Z == other.Z;
        }
        public override int GetHashCode() {
            return HashCode.Combine(X, Y, Z);
        }
        
        /// <summary>
        /// Calculates the squared distance between two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The squared distance between the two vectors.</returns>
        /// </summary>
        public static long DistanceSquared(LVector3 a, LVector3 b) => (a - b).LengthSquared;
        
        /// <summary>
        /// Calculates the distance between two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The distance between the two vectors.</returns>
        /// </summary>
        public static double Distance(LVector3 a, LVector3 b) => (a - b).Length;

        /// <summary>
        /// Calculates the dot product of two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The dot product of the two vectors.</returns>
        /// </summary>
        public static long Dot(LVector3 a, LVector3 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        /// <summary>
        /// Calculates the cross product of two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The cross product of the two vectors.</returns>
        /// </summary>
        public static LVector3 Cross(LVector3 a, LVector3 b) {
            return new LVector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }


        /// <summary>
        /// Absolute value of a LVector3 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The vector with absolute component values.</returns>
        /// </summary>
        public static LVector3 Abs(LVector3 v) => new((long)System.Math.Abs(v.X), (long)System.Math.Abs(v.Y), (long)System.Math.Abs(v.Z));
        /// <summary>
        /// Returns the minimum components of two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the minimum components.</returns>
        /// </summary>
        public static LVector3 ComponentMin(LVector3 a, LVector3 b) => new((long)System.Math.Min(a.X, b.X), (long)System.Math.Min(a.Y, b.Y), (long)System.Math.Min(a.Z, b.Z));
        /// <summary>
        /// Returns the maximum components of two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the maximum components.</returns>
        /// </summary>
        public static LVector3 ComponentMax(LVector3 a, LVector3 b) => new((long)System.Math.Max(a.X, b.X), (long)System.Math.Max(a.Y, b.Y), (long)System.Math.Max(a.Z, b.Z));
        /// <summary>
        /// Returns linearly interpolated vector between two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
        /// <returns>The interpolated vector.</returns>
        /// </summary>
        public static DVector3 Lerp(LVector3 a, LVector3 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t));
        
        /// <summary>
        /// Adds two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The sum of the two vectors.</returns>
        /// </summary>
        public static LVector3 operator +(LVector3 a, LVector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        /// <summary>
        /// Subtracts two LVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The difference of the two vectors.</returns>
        /// </summary>
        public static LVector3 operator -(LVector3 a, LVector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        /// <summary>
        /// Multiplies a LVector3 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static LVector3 operator *(LVector3 v, long scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar);
        /// <summary>
        /// Multiplies a scalar by a LVector3 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static LVector3 operator *(long scalar, LVector3 v) => v * scalar;
        /// <summary>
        /// Multiplies a LVector3 vector component-wise by another LVector3 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise multiplied vector.</returns>
        /// </summary>
        public static LVector3 operator *(LVector3 a, LVector3 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        /// <summary>
        /// Divides a LVector3 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static LVector3 operator /(LVector3 v, long scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar);
        /// <summary>
        /// Divides a scalar by a LVector3 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static LVector3 operator /(long scalar, LVector3 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z);
        /// <summary>
        /// Divides a LVector3 vector component-wise by another LVector3 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise divided vector.</returns>
        /// </summary>
        public static LVector3 operator /(LVector3 a, LVector3 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
        /// <summary>
        /// Negates a LVector3 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The negated vector.</returns>
        /// </summary>
        public static LVector3 operator -(LVector3 v) => new(-v.X, -v.Y, -v.Z);
        
}
