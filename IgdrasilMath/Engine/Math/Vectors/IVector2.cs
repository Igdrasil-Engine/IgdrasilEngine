
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    
/// <summary>
/// Represents a 2-dimensional vector with components of file.type int.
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
        /// 
        /// <param name="x">The X component of the vector.</param>
        /// 
        /// <param name="y">The Y component of the vector.</param>
        /// 
        /// </summary>
        public IVector2(int x, int y) {
            X = x;
            Y = y;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="IVector2"/> struct by copying another vector.
        /// <param name="other">The vector to copy.</param>
        /// </summary>
        public IVector2(IVector2 other) {
            X = other.X;
            Y = other.Y;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="IVector2"/> struct from a IVector3 by dropping extra components.
        /// <param name="other">The IVector3 to convert.</param>
        /// </summary>
        public IVector2(IVector3 other) {
            X = other.X;
            Y = other.Y;
        }
        /// <summary>
        /// Returns squared length of the vector.
        /// <returns>The squared length of the vector.</returns>
        /// </summary>
        public int LengthSquared =>X * X + Y * Y;
        /// <summary>
        /// Returns length of the vector.
        /// <returns>The length of the vector.</returns>
        /// </summary>
        public float Length => MathF.Sqrt(LengthSquared);
        public FVector2 Normalized =>X == 0 && Y == 0? FVector2.Zero : new FVector2(X, Y) / Length;

        /// <summary>
        /// Returns a vector with all components set to zero.
        /// <returns>A zero vector.</returns>
        /// </summary>
        public static IVector2 Zero => new((int)0, (int)0);
        /// <summary>
        /// Returns a vector with all components set to one.
        /// <returns>A one vector.</returns>
        /// </summary>
        public static IVector2 One => new((int)1, (int)1);

        /// <summary>
        /// Returns a unit vector pointing in the positive X direction.
        /// <returns>A unit vector in the positive X direction.</returns>
        /// </summary>
        public static IVector2 Right => new((int)1, (int)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative X direction.
        /// <returns>A unit vector in the negative X direction.</returns>
        /// </summary>
        public static IVector2 Left => new((int)-1, (int)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Y direction.
        /// <returns>A unit vector in the positive Y direction.</returns>
        /// </summary>
        public static IVector2 Up => new((int)0, (int)1);
        /// <summary>
        /// Returns a unit vector pointing in the negative Y direction.
        /// <returns>A unit vector in the negative Y direction.</returns>
        /// </summary>
        public static IVector2 Down => new((int)0, (int)-1);


        public override string ToString() {
            return $"({X:E4}, {Y:E4})";
        }
        public override bool Equals(object? obj) {
            if (obj is not IVector2 other) return false;
            return X == other.X && Y == other.Y;
        }
        public override int GetHashCode() {
            return HashCode.Combine(X, Y);
        }
        
        /// <summary>
        /// Calculates the squared distance between two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The squared distance between the two vectors.</returns>
        /// </summary>
        public static int DistanceSquared(IVector2 a, IVector2 b) => (a - b).LengthSquared;
        
        /// <summary>
        /// Calculates the distance between two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The distance between the two vectors.</returns>
        /// </summary>
        public static float Distance(IVector2 a, IVector2 b) => (a - b).Length;

        /// <summary>
        /// Calculates the dot product of two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The dot product of the two vectors.</returns>
        /// </summary>
        public static int Dot(IVector2 a, IVector2 b) =>a.X * b.X + a.Y * b.Y;


        /// <summary>
        /// Calculates the cross product (as a scalar) of two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The cross product (as a scalar) of the two vectors.</returns>
        /// </summary>
        public static int Cross(IVector2 a, IVector2 b) {
            return a.X * b.Y - a.Y * b.X;
        }

        /// <summary>
        /// Absolute value of a IVector2 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The vector with absolute component values.</returns>
        /// </summary>
        public static IVector2 Abs(IVector2 v) => new((int)MathF.Abs(v.X), (int)MathF.Abs(v.Y));
        /// <summary>
        /// Returns the minimum components of two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the minimum components.</returns>
        /// </summary>
        public static IVector2 ComponentMin(IVector2 a, IVector2 b) => new((int)MathF.Min(a.X, b.X), (int)MathF.Min(a.Y, b.Y));
        /// <summary>
        /// Returns the maximum components of two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the maximum components.</returns>
        /// </summary>
        public static IVector2 ComponentMax(IVector2 a, IVector2 b) => new((int)MathF.Max(a.X, b.X), (int)MathF.Max(a.Y, b.Y));
        /// <summary>
        /// Returns linearly interpolated vector between two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
        /// <returns>The interpolated vector.</returns>
        /// </summary>
        public static FVector2 Lerp(IVector2 a, IVector2 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));
        
        /// <summary>
        /// Adds two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The sum of the two vectors.</returns>
        /// </summary>
        public static IVector2 operator +(IVector2 a, IVector2 b) => new(a.X + b.X, a.Y + b.Y);
        /// <summary>
        /// Subtracts two IVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The difference of the two vectors.</returns>
        /// </summary>
        public static IVector2 operator -(IVector2 a, IVector2 b) => new(a.X - b.X, a.Y - b.Y);
        /// <summary>
        /// Multiplies a IVector2 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static IVector2 operator *(IVector2 v, int scalar) => new(v.X * scalar, v.Y * scalar);
        /// <summary>
        /// Multiplies a scalar by a IVector2 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static IVector2 operator *(int scalar, IVector2 v) => v * scalar;
        /// <summary>
        /// Multiplies a IVector2 vector component-wise by another IVector2 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise multiplied vector.</returns>
        /// </summary>
        public static IVector2 operator *(IVector2 a, IVector2 b) => new(a.X * b.X, a.Y * b.Y);
        /// <summary>
        /// Divides a IVector2 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static IVector2 operator /(IVector2 v, int scalar) => new(v.X / scalar, v.Y / scalar);
        /// <summary>
        /// Divides a scalar by a IVector2 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static IVector2 operator /(int scalar, IVector2 v) => new(scalar / v.X, scalar / v.Y);
        /// <summary>
        /// Divides a IVector2 vector component-wise by another IVector2 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise divided vector.</returns>
        /// </summary>
        public static IVector2 operator /(IVector2 a, IVector2 b) => new(a.X / b.X, a.Y / b.Y);
        /// <summary>
        /// Negates a IVector2 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The negated vector.</returns>
        /// </summary>
        public static IVector2 operator -(IVector2 v) => new(-v.X, -v.Y);
        
}
