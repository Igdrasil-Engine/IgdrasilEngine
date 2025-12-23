
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Math.Vectors;
  
/// <summary>
/// Represents a quaternion with double components.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DQuaternion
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
      

      public DVector4 ToVector4() => new(X, Y, Z, W);

      /// <summary>
      /// Initializes a new instance of the <see cref="DQuaternion"/> struct.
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
      public DQuaternion(double x, double y, double z, double w) {
          
          X = x;
          
          Y = y;
          
          Z = z;
          
          W = w;
          
      }
      /// <summary>
      /// Initializes a new instance of the <see cref="DQuaternion"/> struct by copying another vector.
      /// <param name="other">The vector to copy.</param>
      /// </summary>
      public DQuaternion(DQuaternion other) {
          
          X = other.X;
          
          Y = other.Y;
          
          Z = other.Z;
          
          W = other.W;
          
      }
      /// <summary>
      /// Initializes a new instance of the <see cref="DQuaternion"/> struct from an axis and an angle.
      /// </summary>
      public DQuaternion(DVector3 axis, double angle)
      {
          axis = axis.Normalized;
          var sin = System.Math.Sin(angle / 2);
          X = axis.X * sin;
          Y = axis.Y * sin;
          Z = axis.Z * sin;
          W = System.Math.Cos(angle / 2);
      }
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

      /// <summary>
      /// Returns the conjugate of the quaternion.
      /// <returns>The conjugate quaternion.</returns>
      /// </summary>
      public DQuaternion Сonjugate => new(-X, -Y, -Z, W);
      /// <summary>
      /// Returns the inverse of the quaternion.
      /// <returns>The inverse quaternion.</returns>
      /// </summary>
      public DQuaternion Inverse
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
      private DVector3 Vector => new(X, Y, Z);
      /// <summary>
      /// Returns the identity quaternion.
      /// <returns>The identity quaternion.</returns>
      /// </summary>
      public static DQuaternion Identity => new(0, 0, 0, 1);

      public static DQuaternion operator *(DQuaternion a, DQuaternion b)
      {
          var aVec = a.Vector;
          var bVec = b.Vector;
          var vec = a.W * bVec + b.W * aVec + DVector3.Cross(aVec, bVec);
          return new DQuaternion(
              vec.X,
              vec.Y,
              vec.Z,
              a.W * b.W - DVector3.Dot(aVec, bVec)
          );
      }
      public static DVector3 operator *(DVector3 vec, DQuaternion q)
      {
          var qVec = q.Vector;
          var c1 = vec * q.W * q.W;
          var c2 = 2 * q.W * DVector3.Cross(qVec, vec);
          var c3 = vec * qVec.LengthSquared - 2 * qVec * DVector3.Dot(qVec, vec);
          return c1 + c2 - c3;
      }
      public static DVector3 operator *(DQuaternion b, DVector3 vec) => vec * b;
    
      public static DQuaternion Exp(DQuaternion q)
      {
          var exp = System.Math.Exp(q.W);
          var len = q.Vector.Length;
          var f = System.Math.Sin(len) * exp / len;
          return new DQuaternion(
              q.X * f,
              q.Y * f,
              q.Z * f,
              System.Math.Cos(len) * exp
          );
      }
      public static DQuaternion Log(DQuaternion q)
      {
          var qLen = q.Length;
          var vLen = q.Vector.Length;
          var f = System.Math.Acos(q.W / qLen) / vLen;
          return new DQuaternion(
              q.X * f,
              q.Y * f,
              q.Z * f,
              System.Math.Log(qLen)
          );
      }
      public static DQuaternion Pow(DQuaternion q, double p)
      {
          var log = Log(q);
          log.X *= p;
          log.Y *= p;
          log.Z *= p;
          log.W *= p;
          return Exp(log);
      }
      public static DQuaternion Lerp(DQuaternion a, DQuaternion b, double t)
      {
          return new DQuaternion(
              MathUtils.Lerp(a.X, b.X, t),
              MathUtils.Lerp(a.Y, b.Y, t),
              MathUtils.Lerp(a.Z, b.Z, t),
              MathUtils.Lerp(a.W, b.W, t)
          );
      }
      public static DQuaternion Slerp(DQuaternion a, DQuaternion b, double t)
      {
          return a * Pow(a.Inverse * b, t);
      }


      public override string ToString() {
          return $"({X:4f}, {Y:4f}, {Z:4f}, {W:4f})";
      }
      public override bool Equals(object? obj) {
          if (obj is not DQuaternion other) return false;
          return X == other.X && Y == other.Y && Z == other.Z && W == other.W;
      }
      public override int GetHashCode() {
          return HashCode.Combine(X, Y, Z, W);
      }
}