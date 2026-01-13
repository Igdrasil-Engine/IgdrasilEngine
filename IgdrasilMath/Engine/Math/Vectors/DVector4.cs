
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    
/// <summary>
/// Represents a 4-dimensional vector with components of file.type double.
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
        /// 
        /// <param name="x">The X component of the vector.</param>
        /// 
        /// <param name="y">The Y component of the vector.</param>
        /// 
        /// <param name="z">The Z component of the vector.</param>
        /// 
        /// <param name="w">The W component of the vector.</param>
        /// 
        /// </summary>
        public DVector4(double x, double y, double z, double w) {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DVector4"/> struct by copying another vector.
        /// <param name="other">The vector to copy.</param>
        /// </summary>
        public DVector4(DVector4 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
            W = other.W;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DVector4"/> struct from a DVector3 by adding W component from parameter.
        /// <param name="other">The DVector3 to convert.</param>
        /// <param name="w">The W component of the vector.</param>
        /// </summary>
        public DVector4(DVector3 other, double w = 0) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
            W = w;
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
        /// Alpha component of the vector.
        /// </summary>
        public double Alpha => W;
        /// <summary>
        /// Returns squared length of the vector.
        /// <returns>The squared length of the vector.</returns>
        /// </summary>
        public double LengthSquared =>X * X + Y * Y + Z * Z + W * W;
        /// <summary>
        /// Returns length of the vector.
        /// <returns>The length of the vector.</returns>
        /// </summary>
        public double Length => System.Math.Sqrt(LengthSquared);
        public DVector4 Normalized =>X == 0 && Y == 0 && Z == 0 && W == 0? DVector4.Zero : new DVector4(X, Y, Z, W) / Length;

        /// <summary>
        /// Returns a vector with all components set to zero.
        /// <returns>A zero vector.</returns>
        /// </summary>
        public static DVector4 Zero => new((double)0, (double)0, (double)0, (double)0);
        /// <summary>
        /// Returns a vector with all components set to one.
        /// <returns>A one vector.</returns>
        /// </summary>
        public static DVector4 One => new((double)1, (double)1, (double)1, (double)1);

        /// <summary>
        /// Returns a unit vector pointing in the positive X direction.
        /// <returns>A unit vector in the positive X direction.</returns>
        /// </summary>
        public static DVector4 Right => new((double)1, (double)0, (double)0, (double)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative X direction.
        /// <returns>A unit vector in the negative X direction.</returns>
        /// </summary>
        public static DVector4 Left => new((double)-1, (double)0, (double)0, (double)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Y direction.
        /// <returns>A unit vector in the positive Y direction.</returns>
        /// </summary>
        public static DVector4 Up => new((double)0, (double)1, (double)0, (double)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative Y direction.
        /// <returns>A unit vector in the negative Y direction.</returns>
        /// </summary>
        public static DVector4 Down => new((double)0, (double)-1, (double)0, (double)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Z direction.
        /// <returns>A unit vector in the positive Z direction.</returns>
        /// </summary>
        public static DVector4 Forward => new((double)0, (double)0, (double)1, (double)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative Z direction.
        /// <returns>A unit vector in the negative Z direction.</returns>
        /// </summary>
        public static DVector4 Backward => new((double)0, (double)0, (double)-1, (double)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive W direction.
        /// <returns>A unit vector in the positive W direction.</returns>
        /// </summary>
        public static DVector4 Ana => new((double)0, (double)0, (double)0, (double)1);
        /// <summary>
        /// Returns a unit vector pointing in the negative W direction.
        /// <returns>A unit vector in the negative W direction.</returns>
        /// </summary>
        public static DVector4 Kata => new((double)0, (double)0, (double)0, (double)-1);


        public override string ToString() {
            return $"({X:E4}, {Y:E4}, {Z:E4}, {W:E4})";
        }
        public override bool Equals(object? obj) {
            if (obj is not DVector4 other) return false;
            return X == other.X && Y == other.Y && Z == other.Z && W == other.W;
        }
        public override int GetHashCode() {
            return HashCode.Combine(X, Y, Z, W);
        }
        
        /// <summary>
        /// Calculates the squared distance between two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The squared distance between the two vectors.</returns>
        /// </summary>
        public static double DistanceSquared(DVector4 a, DVector4 b) => (a - b).LengthSquared;
        
        /// <summary>
        /// Calculates the distance between two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The distance between the two vectors.</returns>
        /// </summary>
        public static double Distance(DVector4 a, DVector4 b) => (a - b).Length;

        /// <summary>
        /// Calculates the dot product of two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The dot product of the two vectors.</returns>
        /// </summary>
        public static double Dot(DVector4 a, DVector4 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;


        /// <summary>
        /// Absolute value of a DVector4 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The vector with absolute component values.</returns>
        /// </summary>
        public static DVector4 Abs(DVector4 v) => new((double)System.Math.Abs(v.X), (double)System.Math.Abs(v.Y), (double)System.Math.Abs(v.Z), (double)System.Math.Abs(v.W));
        /// <summary>
        /// Returns the minimum components of two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the minimum components.</returns>
        /// </summary>
        public static DVector4 ComponentMin(DVector4 a, DVector4 b) => new((double)System.Math.Min(a.X, b.X), (double)System.Math.Min(a.Y, b.Y), (double)System.Math.Min(a.Z, b.Z), (double)System.Math.Min(a.W, b.W));
        /// <summary>
        /// Returns the maximum components of two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the maximum components.</returns>
        /// </summary>
        public static DVector4 ComponentMax(DVector4 a, DVector4 b) => new((double)System.Math.Max(a.X, b.X), (double)System.Math.Max(a.Y, b.Y), (double)System.Math.Max(a.Z, b.Z), (double)System.Math.Max(a.W, b.W));
        /// <summary>
        /// Returns linearly interpolated vector between two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
        /// <returns>The interpolated vector.</returns>
        /// </summary>
        public static DVector4 Lerp(DVector4 a, DVector4 b, double t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t), MathUtils.Lerp(a.W, b.W, t));
        
        /// <summary>
        /// Adds two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The sum of the two vectors.</returns>
        /// </summary>
        public static DVector4 operator +(DVector4 a, DVector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
        /// <summary>
        /// Subtracts two DVector4 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The difference of the two vectors.</returns>
        /// </summary>
        public static DVector4 operator -(DVector4 a, DVector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
        /// <summary>
        /// Multiplies a DVector4 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector4 operator *(DVector4 v, double scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar, v.W * scalar);
        /// <summary>
        /// Multiplies a scalar by a DVector4 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector4 operator *(double scalar, DVector4 v) => v * scalar;
        /// <summary>
        /// Multiplies a DVector4 vector component-wise by another DVector4 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise multiplied vector.</returns>
        /// </summary>
        public static DVector4 operator *(DVector4 a, DVector4 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
        /// <summary>
        /// Divides a DVector4 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector4 operator /(DVector4 v, double scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar, v.W / scalar);
        /// <summary>
        /// Divides a scalar by a DVector4 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static DVector4 operator /(double scalar, DVector4 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z, scalar / v.W);
        /// <summary>
        /// Divides a DVector4 vector component-wise by another DVector4 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise divided vector.</returns>
        /// </summary>
        public static DVector4 operator /(DVector4 a, DVector4 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
        /// <summary>
        /// Negates a DVector4 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The negated vector.</returns>
        /// </summary>
        public static DVector4 operator -(DVector4 v) => new(-v.X, -v.Y, -v.Z, -v.W);
        
                /// <summary>
                /// Converts a <see cref="DVector4"/> to a <see cref="DQuaternion"/>.
                /// <param name="v">The vector to convert.</param>
                /// <returns>The converted quaternion.</returns>
                /// </summary>
                public static implicit operator DQuaternion(DVector4 v) => new(v.X, v.Y, v.Z, v.W);
                
                
}
