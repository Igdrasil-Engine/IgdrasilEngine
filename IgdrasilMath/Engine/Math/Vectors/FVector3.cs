
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
    
/// <summary>
/// Represents a 3-dimensional vector with components of file.type float.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FVector3 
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
        /// The Z component of the vector.
        /// </summary>
        [SerializableField, ShowInInspector] public float Z;


        /// <summary>
        /// Initializes a new instance of the <see cref="FVector3"/> struct.
        /// 
        /// <param name="x">The X component of the vector.</param>
        /// 
        /// <param name="y">The Y component of the vector.</param>
        /// 
        /// <param name="z">The Z component of the vector.</param>
        /// 
        /// </summary>
        public FVector3(float x, float y, float z) {
            X = x;
            Y = y;
            Z = z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="FVector3"/> struct by copying another vector.
        /// <param name="other">The vector to copy.</param>
        /// </summary>
        public FVector3(FVector3 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="FVector3"/> struct from a FVector4 by dropping extra components.
        /// <param name="other">The FVector4 to convert.</param>
        /// </summary>
        public FVector3(FVector4 other) {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="FVector3"/> struct from a FVector2 by adding Z component from parameter.
        /// <param name="other">The FVector2 to convert.</param>
        /// <param name="z">The Z component of the vector.</param>
        /// </summary>
        public FVector3(FVector2 other, float z = 0) {
            X = other.X;
            Y = other.Y;
            Z = z;
        }
        
        /// <summary>
        /// Red component of the vector.
        /// </summary>
        public float Red => X;
        
        /// <summary>
        /// Green component of the vector.
        /// </summary>
        public float Green => Y;
        
        /// <summary>
        /// Blue component of the vector.
        /// </summary>
        public float Blue => Z;
        /// <summary>
        /// Returns squared length of the vector.
        /// <returns>The squared length of the vector.</returns>
        /// </summary>
        public float LengthSquared =>X * X + Y * Y + Z * Z;
        /// <summary>
        /// Returns length of the vector.
        /// <returns>The length of the vector.</returns>
        /// </summary>
        public float Length => MathF.Sqrt(LengthSquared);
        public FVector3 Normalized =>X == 0 && Y == 0 && Z == 0? FVector3.Zero : new FVector3(X, Y, Z) / Length;

        /// <summary>
        /// Returns a vector with all components set to zero.
        /// <returns>A zero vector.</returns>
        /// </summary>
        public static FVector3 Zero => new((float)0, (float)0, (float)0);
        /// <summary>
        /// Returns a vector with all components set to one.
        /// <returns>A one vector.</returns>
        /// </summary>
        public static FVector3 One => new((float)1, (float)1, (float)1);

        /// <summary>
        /// Returns a unit vector pointing in the positive X direction.
        /// <returns>A unit vector in the positive X direction.</returns>
        /// </summary>
        public static FVector3 Right => new((float)1, (float)0, (float)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative X direction.
        /// <returns>A unit vector in the negative X direction.</returns>
        /// </summary>
        public static FVector3 Left => new((float)-1, (float)0, (float)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Y direction.
        /// <returns>A unit vector in the positive Y direction.</returns>
        /// </summary>
        public static FVector3 Up => new((float)0, (float)1, (float)0);
        /// <summary>
        /// Returns a unit vector pointing in the negative Y direction.
        /// <returns>A unit vector in the negative Y direction.</returns>
        /// </summary>
        public static FVector3 Down => new((float)0, (float)-1, (float)0);

        /// <summary>
        /// Returns a unit vector pointing in the positive Z direction.
        /// <returns>A unit vector in the positive Z direction.</returns>
        /// </summary>
        public static FVector3 Forward => new((float)0, (float)0, (float)1);
        /// <summary>
        /// Returns a unit vector pointing in the negative Z direction.
        /// <returns>A unit vector in the negative Z direction.</returns>
        /// </summary>
        public static FVector3 Backward => new((float)0, (float)0, (float)-1);


        public override string ToString() {
            return $"({X:E4}, {Y:E4}, {Z:E4})";
        }
        public override bool Equals(object? obj) {
            if (obj is not FVector3 other) return false;
            return X == other.X && Y == other.Y && Z == other.Z;
        }
        public override int GetHashCode() {
            return HashCode.Combine(X, Y, Z);
        }
        
        /// <summary>
        /// Calculates the squared distance between two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The squared distance between the two vectors.</returns>
        /// </summary>
        public static float DistanceSquared(FVector3 a, FVector3 b) => (a - b).LengthSquared;
        
        /// <summary>
        /// Calculates the distance between two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The distance between the two vectors.</returns>
        /// </summary>
        public static float Distance(FVector3 a, FVector3 b) => (a - b).Length;

        /// <summary>
        /// Calculates the dot product of two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The dot product of the two vectors.</returns>
        /// </summary>
        public static float Dot(FVector3 a, FVector3 b) =>a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        /// <summary>
        /// Calculates the cross product of two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The cross product of the two vectors.</returns>
        /// </summary>
        public static FVector3 Cross(FVector3 a, FVector3 b) {
            return new FVector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }


        /// <summary>
        /// Absolute value of a FVector3 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The vector with absolute component values.</returns>
        /// </summary>
        public static FVector3 Abs(FVector3 v) => new((float)MathF.Abs(v.X), (float)MathF.Abs(v.Y), (float)MathF.Abs(v.Z));
        /// <summary>
        /// Returns the minimum components of two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the minimum components.</returns>
        /// </summary>
        public static FVector3 ComponentMin(FVector3 a, FVector3 b) => new((float)MathF.Min(a.X, b.X), (float)MathF.Min(a.Y, b.Y), (float)MathF.Min(a.Z, b.Z));
        /// <summary>
        /// Returns the maximum components of two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The vector with the maximum components.</returns>
        /// </summary>
        public static FVector3 ComponentMax(FVector3 a, FVector3 b) => new((float)MathF.Max(a.X, b.X), (float)MathF.Max(a.Y, b.Y), (float)MathF.Max(a.Z, b.Z));
        /// <summary>
        /// Returns linearly interpolated vector between two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <param name="t">The interpolation factor (0.0 - 1.0).</param>
        /// <returns>The interpolated vector.</returns>
        /// </summary>
        public static FVector3 Lerp(FVector3 a, FVector3 b, float t) => new(MathUtils.Lerp(a.X, b.X, t), MathUtils.Lerp(a.Y, b.Y, t), MathUtils.Lerp(a.Z, b.Z, t));
        
        /// <summary>
        /// Adds two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The sum of the two vectors.</returns>
        /// </summary>
        public static FVector3 operator +(FVector3 a, FVector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        /// <summary>
        /// Subtracts two FVector3 vectors.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The difference of the two vectors.</returns>
        /// </summary>
        public static FVector3 operator -(FVector3 a, FVector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        /// <summary>
        /// Multiplies a FVector3 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector3 operator *(FVector3 v, float scalar) => new(v.X * scalar, v.Y * scalar, v.Z * scalar);
        /// <summary>
        /// Multiplies a scalar by a FVector3 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector3 operator *(float scalar, FVector3 v) => v * scalar;
        /// <summary>
        /// Multiplies a FVector3 vector component-wise by another FVector3 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise multiplied vector.</returns>
        /// </summary>
        public static FVector3 operator *(FVector3 a, FVector3 b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        /// <summary>
        /// Divides a FVector3 vector by a scalar.
        /// <param name="v">The vector.</param>
        /// <param name="scalar">The scalar.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector3 operator /(FVector3 v, float scalar) => new(v.X / scalar, v.Y / scalar, v.Z / scalar);
        /// <summary>
        /// Divides a scalar by a FVector3 vector.
        /// <param name="scalar">The scalar.</param>
        /// <param name="v">The vector.</param>
        /// <returns>The scaled vector.</returns>
        /// </summary>
        public static FVector3 operator /(float scalar, FVector3 v) => new(scalar / v.X, scalar / v.Y, scalar / v.Z);
        /// <summary>
        /// Divides a FVector3 vector component-wise by another FVector3 vector.
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The component-wise divided vector.</returns>
        /// </summary>
        public static FVector3 operator /(FVector3 a, FVector3 b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
        /// <summary>
        /// Negates a FVector3 vector.
        /// <param name="v">The vector.</param>
        /// <returns>The negated vector.</returns>
        /// </summary>
        public static FVector3 operator -(FVector3 v) => new(-v.X, -v.Y, -v.Z);
        
}
