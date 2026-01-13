
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    
/// <summary>
/// Represents a 2-dimensional vector with components of file.type float.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FVector2 
{

        /// <summary>
        /// The X component of the vector.
        /// </summary>
        [SerializableField, ShowInInspector] public float X;

        /// <summary>
        /// The Y component of the vector.
        /// </summary>
        [SerializableField, ShowInInspector] public float Y;


        /// <summary>
        /// Initializes a new instance of the <see cref="FVector2"/> struct.
        /// 
        /// <param name="x">The X component of the vector.</param>
        /// 
        /// <param name="y">The Y component of the vector.</param>
        /// 
        /// </summary>
        public FVector2(float x, float y) {
            X = x;
            Y = y;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="FVector2"/> struct by copying another vector.
        /// <param name="other">The vector to copy.</param>
        /// </summary>
        public FVector2(FVector2 other) {
            X = other.X;
            Y = other.Y;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="FVector2"/> struct from a FVector3 by dropping extra components.
        /// <param name="other">The FVector3 to convert.</param>
        /// </summary>
        public FVector2(FVector3 other) {
            X = other.X;
            Y = other.Y;
        }
        /// <summary>
        /// Returns squared length of the vector.
        /// <returns>The squared length of the vector.</returns>
        /// </summary>
        public float LengthSquared =>X * X + Y * Y;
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
        public static FVector2 Zero => new((float)0, (float)0);
        /// <summary>
        /// Returns a vector with all components set to one.
        /// <returns>A one vector.</returns>
        /// </summary>
        public static FVector2 One => new((float)1, (float)1);

        /// <summary>
        /// Returns a unit vector pointing in the positive X direction.
        /// <returns>A unit vector in the positive X direction.</returns>
        /// </summary>
        public static FVector2 Right => new((float)1, (float)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative X direction.
        /// <returns>A unit vector in the negative X direction.</returns>
        /// </summary>
        public static FVector2 Left => new((float)-1, (float)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Y direction.
        /// <returns>A unit vector in the positive Y direction.</returns>
        /// </summary>
        public static FVector2 Up => new((float)0, (float)1);
        /// <summary>
        /// Returns a unit vector pointing in the negative Y direction.
        /// <returns>A unit vector in the negative Y direction.</returns>
        /// </summary>
        public static FVector2 Down => new((float)0, (float)-1);


        public override string ToString() {
            return $"({X:E4}, {Y:E4})";
        }
        public override bool Equals(object? obj) {
            if (obj is not FVector2 other) return false;
            return X == other.X && Y == other.Y;
        }
        public override int GetHashCode() {
            return HashCode.Combine(X, Y);
        }
        
        /// <summary>
        /// Calculates the squared distance between two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The squared distance between the two vectors.</returns>
        /// </summary>
        public static float DistanceSquared(FVector2 a, FVector2 b) => (a - b).LengthSquared;
        
        /// <summary>
        /// Calculates the distance between two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The distance between the two vectors.</returns>
        /// </summary>
        public static float Distance(FVector2 a, FVector2 b) => (a - b).Length;

        /// <summary>
        /// Calculates the dot product of two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The dot product of the two vectors.</returns>
        /// </summary>
        public static float Dot(FVector2 a, FVector2 b) =>a.X * b.X + a.Y * b.Y;


        /// <summary>
        /// Calculates the cross product (as a scalar) of two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The cross product (as a scalar) of the two vectors.</returns>
        /// </summary>
        public static float Cross(FVector2 a, FVector2 b) {
            return a.X * b.Y - a.Y * b.X;
        }

        /// <summary>
        /// Absolute value of a FVector2 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The vector with absolute component values.</returns>
        /// </summary>
        public static FVector2 Abs(FVector2 v) => new((float)MathF.Abs(v.X), (float)MathF.Abs(v.Y));
        /// <summary>
        /// Returns the minimum components of two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the minimum components.</returns>
        /// </summary>
        public static FVector2 ComponentMin(FVector2 a, FVector2 b) => new((float)MathF.Min(a.X, b.X), (float)MathF.Min(a.Y, b.Y));
        /// <summary>
        /// Returns the maximum components of two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the maximum components.</returns>
        /// </summary>
        public static FVector2 ComponentMax(FVector2 a, FVector2 b) => new((float)MathF.Max(a.X, b.X), (float)MathF.Max(a.Y, b.Y));
        /// <summary>
        /// Returns linearly interpolated vector between two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
        /// <returns>The interpolated vector.</returns>
        /// </summary>
        public static FVector2 Lerp(FVector2 a, FVector2 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t));
        
        /// <summary>
        /// Adds two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The sum of the two vectors.</returns>
        /// </summary>
        public static FVector2 operator +(FVector2 a, FVector2 b) => new(a.X + b.X, a.Y + b.Y);
        /// <summary>
        /// Subtracts two FVector2 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The difference of the two vectors.</returns>
        /// </summary>
        public static FVector2 operator -(FVector2 a, FVector2 b) => new(a.X - b.X, a.Y - b.Y);
        /// <summary>
        /// Multiplies a FVector2 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector2 operator *(FVector2 v, float scalar) => new(v.X * scalar, v.Y * scalar);
        /// <summary>
        /// Multiplies a scalar by a FVector2 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector2 operator *(float scalar, FVector2 v) => v * scalar;
        /// <summary>
        /// Multiplies a FVector2 vector component-wise by another FVector2 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise multiplied vector.</returns>
        /// </summary>
        public static FVector2 operator *(FVector2 a, FVector2 b) => new(a.X * b.X, a.Y * b.Y);
        /// <summary>
        /// Divides a FVector2 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector2 operator /(FVector2 v, float scalar) => new(v.X / scalar, v.Y / scalar);
        /// <summary>
        /// Divides a scalar by a FVector2 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector2 operator /(float scalar, FVector2 v) => new(scalar / v.X, scalar / v.Y);
        /// <summary>
        /// Divides a FVector2 vector component-wise by another FVector2 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise divided vector.</returns>
        /// </summary>
        public static FVector2 operator /(FVector2 a, FVector2 b) => new(a.X / b.X, a.Y / b.Y);
        /// <summary>
        /// Negates a FVector2 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The negated vector.</returns>
        /// </summary>
        public static FVector2 operator -(FVector2 v) => new(-v.X, -v.Y);
        
}
