
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
  
/// <summary>
/// Represents a quaternion with float components.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FQuaternion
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
      /// The W component of the vector.
      /// </summary>
      [SerializableField, ShowInInspector] public float W;
      

      public FVector4 ToVector4() => new(X, Y, Z, W);

      /// <summary>
      /// Initializes a new instance of the <see cref="FQuaternion"/> struct.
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
      public FQuaternion(float x, float y, float z, float w) {
          
          X = x;
          
          Y = y;
          
          Z = z;
          
          W = w;
          
      }
      /// <summary>
      /// Initializes a new instance of the <see cref="FQuaternion"/> struct by copying another vector.
      /// <param name="other">The vector to copy.</param>
      /// </summary>
      public FQuaternion(FQuaternion other) {
          
          X = other.X;
          
          Y = other.Y;
          
          Z = other.Z;
          
          W = other.W;
          
      }
      /// <summary>
      /// Initializes a new instance of the <see cref="FQuaternion"/> struct from an axis and an angle.
      /// </summary>
      public FQuaternion(FVector3 axis, float angle)
      {
          axis = axis.Normalized;
          var sin = MathF.Sin(angle / 2);
          X = axis.X * sin;
          Y = axis.Y * sin;
          Z = axis.Z * sin;
          W = MathF.Cos(angle / 2);
      }
      /// <summary>
      /// Returns squared length of the vector.
      /// <returns>The squared length of the vector.</returns>
      /// </summary>
      public float LengthSquared =>X * X + Y * Y + Z * Z + W * W;
      /// <summary>
      /// Returns length of the vector.
      /// <returns>The length of the vector.</returns>
      /// </summary>
      public float Length => MathF.Sqrt(LengthSquared);

      /// <summary>
      /// Returns the conjugate of the quaternion.
      /// <returns>The conjugate quaternion.</returns>
      /// </summary>
      public FQuaternion Сonjugate => new(-X, -Y, -Z, W);
      /// <summary>
      /// Returns the inverse of the quaternion.
      /// <returns>The inverse quaternion.</returns>
      /// </summary>
      public FQuaternion Inverse
      {
          get
          {
              var q = Сonjugate;
              var sqr = LengthSquared;
              q.X /= sqr;
              q.Y /= sqr;
              q.Z /= sqr;
              q.W /= sqr;
              return q;
          }
      }
      /// <summary>
      /// Returns the vector part of the quaternion.
      /// <returns>The vector part.</returns>
      /// </summary>
      private FVector3 Vector => new(X, Y, Z);
      /// <summary>
      /// Returns the identity quaternion.
      /// <returns>The identity quaternion.</returns>
      /// </summary>
      public static FQuaternion Identity => new(0, 0, 0, 1);

      public static FQuaternion operator *(FQuaternion a, FQuaternion b)
      {
          var aVec = a.Vector;
          var bVec = b.Vector;
          var vec = a.W * bVec + b.W * aVec + FVector3.Cross(aVec, bVec);
          return new FQuaternion(
              vec.X,
              vec.Y,
              vec.Z,
              a.W * b.W - FVector3.Dot(aVec, bVec)
          );
      }
      public static FVector3 operator *(FVector3 vec, FQuaternion q)
      {
          var qVec = q.Vector;
          var c1 = vec * q.W * q.W;
          var c2 = 2 * q.W * FVector3.Cross(qVec, vec);
          var c3 = vec * qVec.LengthSquared - 2 * qVec * FVector3.Dot(qVec, vec);
          return c1 + c2 - c3;
      }
      public static FVector3 operator *(FQuaternion b, FVector3 vec) => vec * b;
    
      public static FQuaternion Exp(FQuaternion q)
      {
          var exp = MathF.Exp(q.W);
          var len = q.Vector.Length;
          var f = MathF.Sin(len) * exp / len;
          return new FQuaternion(
              q.X * f,
              q.Y * f,
              q.Z * f,
              MathF.Cos(len) * exp
          );
      }
      public static FQuaternion Log(FQuaternion q)
      {
          var qLen = q.Length;
          var vLen = q.Vector.Length;
          var f = MathF.Acos(q.W / qLen) / vLen;
          return new FQuaternion(
              q.X * f,
              q.Y * f,
              q.Z * f,
              MathF.Log(qLen)
          );
      }
      public static FQuaternion Pow(FQuaternion q, float p)
      {
          var log = Log(q);
          log.X *= p;
          log.Y *= p;
          log.Z *= p;
          log.W *= p;
          return Exp(log);
      }
      public static FQuaternion Lerp(FQuaternion a, FQuaternion b, float t)
      {
          return new FQuaternion(
              MathUtils.Lerp(a.X, b.X, t),
              MathUtils.Lerp(a.Y, b.Y, t),
              MathUtils.Lerp(a.Z, b.Z, t),
              MathUtils.Lerp(a.W, b.W, t)
          );
      }
      public static FQuaternion Slerp(FQuaternion a, FQuaternion b, float t)
      {
          return a * Pow(a.Inverse * b, t);
      }


      public override string ToString() {
          return $"({X:4f}, {Y:4f}, {Z:4f}, {W:4f})";
      }
      public override bool Equals(object? obj) {
          if (obj is not FQuaternion other) return false;
          return X == other.X && Y == other.Y && Z == other.Z && W == other.W;
      }
      public override int GetHashCode() {
          return HashCode.Combine(X, Y, Z, W);
      }
}