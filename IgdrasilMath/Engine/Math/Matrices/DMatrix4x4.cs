
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Matrices;
/// <summary>
/// Represents a 4x4 matrix of double values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DMatrix4x4  
{
    /// <summary>
    /// The element at row 0, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M00;
    
    /// <summary>
    /// The element at row 0, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M01;
    
    /// <summary>
    /// The element at row 0, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public double M02;
    
    /// <summary>
    /// The element at row 0, column 3.
    /// </summary>
    [SerializableField, ShowInInspector] public double M03;
    
    /// <summary>
    /// The element at row 1, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M10;
    
    /// <summary>
    /// The element at row 1, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M11;
    
    /// <summary>
    /// The element at row 1, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public double M12;
    
    /// <summary>
    /// The element at row 1, column 3.
    /// </summary>
    [SerializableField, ShowInInspector] public double M13;
    
    /// <summary>
    /// The element at row 2, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M20;
    
    /// <summary>
    /// The element at row 2, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M21;
    
    /// <summary>
    /// The element at row 2, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public double M22;
    
    /// <summary>
    /// The element at row 2, column 3.
    /// </summary>
    [SerializableField, ShowInInspector] public double M23;
    
    /// <summary>
    /// The element at row 3, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M30;
    
    /// <summary>
    /// The element at row 3, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M31;
    
    /// <summary>
    /// The element at row 3, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public double M32;
    
    /// <summary>
    /// The element at row 3, column 3.
    /// </summary>
    [SerializableField, ShowInInspector] public double M33;
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix4x4 "/> struct.
    /// </summary>
    public DMatrix4x4 (double m00, double m01, double m02, double m03, double m10, double m11, double m12, double m13, double m20, double m21, double m22, double m23, double m30, double m31, double m32, double m33)
    {
        M00 = m00;
        M01 = m01;
        M02 = m02;
        M03 = m03;
        M10 = m10;
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M20 = m20;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M30 = m30;
        M31 = m31;
        M32 = m32;
        M33 = m33;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix4x4 "/> struct as copy of another matrix.
    /// </summary>
    public DMatrix4x4 (DMatrix4x4  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M02 = other.M02;
        M03 = other.M03;
        M10 = other.M10;
        M11 = other.M11;
        M12 = other.M12;
        M13 = other.M13;
        M20 = other.M20;
        M21 = other.M21;
        M22 = other.M22;
        M23 = other.M23;
        M30 = other.M30;
        M31 = other.M31;
        M32 = other.M32;
        M33 = other.M33;
    }
    /// <summary>
    /// Identity matrix.
    /// </summary>
    public static readonly DMatrix4x4  Identity = new(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);

    /// <summary>
    /// Determinant of the matrix.
    /// </summary>
    public double Determinant {
        get {
            var a0 = new DMatrix3x3(M11, M12, M13, M21, M22, M23, M31, M32, M33).Determinant;
            var c0 = M00 * a0;
            var a1 = -new DMatrix3x3(M10, M12, M13, M20, M22, M23, M30, M32, M33).Determinant;
            var c1 = M01 * a1;
            var a2 = new DMatrix3x3(M10, M11, M13, M20, M21, M23, M30, M31, M33).Determinant;
            var c2 = M02 * a2;
            var a3 = -new DMatrix3x3(M10, M11, M12, M20, M21, M22, M30, M31, M32).Determinant;
            var c3 = M03 * a3;
            return c0 + c1 + c2 + c3;
        }
    }
    /// <summary>
    /// Inverse of the matrix.
    /// </summary>
    public DMatrix4x4  Inverse {
        get {var a00 = new DMatrix3x3(M11, M12, M13, M21, M22, M23, M31, M32, M33).Determinant;
            var c00 = M00 * a00;
            var a01 = -new DMatrix3x3(M10, M12, M13, M20, M22, M23, M30, M32, M33).Determinant;
            var c01 = M01 * a01;
            var a02 = new DMatrix3x3(M10, M11, M13, M20, M21, M23, M30, M31, M33).Determinant;
            var c02 = M02 * a02;
            var a03 = -new DMatrix3x3(M10, M11, M12, M20, M21, M22, M30, M31, M32).Determinant;
            var c03 = M03 * a03;
            var a10 = -new DMatrix3x3(M01, M02, M03, M21, M22, M23, M31, M32, M33).Determinant;
            
            var a11 = new DMatrix3x3(M00, M02, M03, M20, M22, M23, M30, M32, M33).Determinant;
            
            var a12 = -new DMatrix3x3(M00, M01, M03, M20, M21, M23, M30, M31, M33).Determinant;
            
            var a13 = new DMatrix3x3(M00, M01, M02, M20, M21, M22, M30, M31, M32).Determinant;
            
            var a20 = new DMatrix3x3(M01, M02, M03, M11, M12, M13, M31, M32, M33).Determinant;
            
            var a21 = -new DMatrix3x3(M00, M02, M03, M10, M12, M13, M30, M32, M33).Determinant;
            
            var a22 = new DMatrix3x3(M00, M01, M03, M10, M11, M13, M30, M31, M33).Determinant;
            
            var a23 = -new DMatrix3x3(M00, M01, M02, M10, M11, M12, M30, M31, M32).Determinant;
            
            var a30 = -new DMatrix3x3(M01, M02, M03, M11, M12, M13, M21, M22, M23).Determinant;
            
            var a31 = new DMatrix3x3(M00, M02, M03, M10, M12, M13, M20, M22, M23).Determinant;
            
            var a32 = -new DMatrix3x3(M00, M01, M03, M10, M11, M13, M20, M21, M23).Determinant;
            
            var a33 = new DMatrix3x3(M00, M01, M02, M10, M11, M12, M20, M21, M22).Determinant;
            
            var inv = 1 / (c00 + c01 + c02 + c03);
            return new DMatrix4x4 (a00 * inv, a10 * inv, a20 * inv, a30 * inv, a01 * inv, a11 * inv, a21 * inv, a31 * inv, a02 * inv, a12 * inv, a22 * inv, a32 * inv, a03 * inv, a13 * inv, a23 * inv, a33 * inv);
        }
    }
    /// <summary>
    /// Scale matrix by a scalar.
    /// </summary>
    public static void Scale(ref DMatrix4x4  matrix, double scale) {
        matrix *= new DMatrix4x4 (scale, 0, 0, 0, 0, scale, 0, 0, 0, 0, scale, 0, 0, 0, 0, 1);
    }
    /// <summary>
    /// Translate matrix by a vector.
    /// </summary>
    public static void Translate(ref DMatrix4x4  matrix, DVector3 translation)
    {
        matrix *= new DMatrix4x4 (1, 0, 0, translation.X, 0, 1, 0, translation.Y, 0, 0, 1, translation.Z, 0, 0, 0, 1);
    }
    /// <summary>
    /// Scale matrix by a vector.
    /// </summary>
    public static void Scale(ref DMatrix4x4  matrix, DVector3 scale) =>
        matrix *= new DMatrix4x4 (scale.X, 0, 0, 0, 0, scale.Y, 0, 0, 0, 0, scale.Z, 0, 0, 0, 0, 1);
    /// <summary>
    /// Rotates matrix around the X axis.
    /// </summary>
    public static void RotateX(ref DMatrix4x4  transform, float angle)
    {
        var cos = System.Math.Cos(angle);
        var sin = System.Math.Sin(angle);
        transform *= new DMatrix4x4 (
            1, 0, 0, 0,
            0, cos, -sin, 0,
            0, sin, cos, 0,
            0, 0, 0, 1
        );
    }
    /// <summary>
    /// Rotates matrix around the Y axis.
    /// </summary>
    public static void RotateY(ref DMatrix4x4  transform, float angle)
    {
        var cos = System.Math.Cos(angle);
        var sin = System.Math.Sin(angle);
        transform *= new DMatrix4x4 (
            cos, 0, -sin, 0,
            0, 1, 0, 0,
            sin, 0, cos, 0,
            0, 0, 0, 1
        );
    }
    /// <summary>
    /// Rotates matrix around the Z axis.
    /// </summary>
    public static void RotateZ(ref DMatrix4x4  transform, float angle)
    {
        var cos = System.Math.Cos(angle);
        var sin = System.Math.Sin(angle);
        transform *= new DMatrix4x4 (
            cos, -sin, 0, 0,
            sin, cos, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1
        );
    }
    /// <summary>
    /// Rotates matrix by quaternion.
    /// </summary>
    public static void Rotate(ref DMatrix4x4  transform, DQuaternion rotation)
    {
        var x2 = rotation.X * rotation.X;
        var y2 = rotation.Y * rotation.Y;
        var z2 = rotation.Z * rotation.Z;
        var d = rotation.W * rotation.W - x2 - y2 - z2;
      
        var rxy = 2 * rotation.X * rotation.Y;
        var rxz = 2 * rotation.X * rotation.Z;
        var rxw = 2 * rotation.X * rotation.W;
        var ryz = 2 * rotation.Y * rotation.Z;
        var ryw = 2 * rotation.Y * rotation.W;
        var rzw = 2 * rotation.Z * rotation.W;
      
        transform *= new DMatrix4x4 (
          d + 2 * x2,	rxy - rzw,	rxz + ryw,	0,
          rxy + rzw,	d + 2 * y2,	ryz - rxw,	0,
          rxz - ryw,	ryz + rxw,	d + 2 * z2,	0,
          0,			0,			0,			1
        );
    }
    
    

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public DMatrix4x4 Transpose => new(M00, M10, M20, M30, M01, M11, M21, M31, M02, M12, M22, M32, M03, M13, M23, M33);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}, {M02:f4}, {M03:f4}|\n|{M10:f4}, {M11:f4}, {M12:f4}, {M13:f4}|\n|{M20:f4}, {M21:f4}, {M22:f4}, {M23:f4}|\n|{M30:f4}, {M31:f4}, {M32:f4}, {M33:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<double>(DMatrix4x4  matrix) => new[] {matrix.M00, matrix.M01, matrix.M02, matrix.M03, matrix.M10, matrix.M11, matrix.M12, matrix.M13, matrix.M20, matrix.M21, matrix.M22, matrix.M23, matrix.M30, matrix.M31, matrix.M32, matrix.M33};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static DMatrix4x4  operator +(DMatrix4x4  a, DMatrix4x4  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M02 + b.M02, a.M03 + b.M03, a.M10 + b.M10, a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13, a.M20 + b.M20, a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23, a.M30 + b.M30, a.M31 + b.M31, a.M32 + b.M32, a.M33 + b.M33);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static DMatrix4x4  operator -(DMatrix4x4  a, DMatrix4x4  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M02 - b.M02, a.M03 - b.M03, a.M10 - b.M10, a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13, a.M20 - b.M20, a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23, a.M30 - b.M30, a.M31 - b.M31, a.M32 - b.M32, a.M33 - b.M33);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix4x4  operator *(DMatrix4x4  matrix, double scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M03 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar, matrix.M30 * scalar, matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix4x4  operator *(double scalar, DMatrix4x4  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M03 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar, matrix.M30 * scalar, matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static DMatrix4x4  operator /(DMatrix4x4  matrix, double scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M02 / scalar, matrix.M03 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar, matrix.M20 / scalar, matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar, matrix.M30 / scalar, matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static DMatrix4x4  operator /(double scalar, DMatrix4x4  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M02, scalar / matrix.M03, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M12, scalar / matrix.M13, scalar / matrix.M20, scalar / matrix.M21, scalar / matrix.M22, scalar / matrix.M23, scalar / matrix.M30, scalar / matrix.M31, scalar / matrix.M32, scalar / matrix.M33);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static DVector4 operator *(DMatrix4x4  matrix, DVector4 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y + matrix.M02 * vector.Z + matrix.M03 * vector.W, matrix.M10 * vector.X + matrix.M11 * vector.Y + matrix.M12 * vector.Z + matrix.M13 * vector.W, matrix.M20 * vector.X + matrix.M21 * vector.Y + matrix.M22 * vector.Z + matrix.M23 * vector.W, matrix.M30 * vector.X + matrix.M31 * vector.Y + matrix.M32 * vector.Z + matrix.M33 * vector.W);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static DVector4 operator *(DVector4 vector, DMatrix4x4  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10 + vector.Z * matrix.M20 + vector.W * matrix.M30, vector.X * matrix.M01 + vector.Y * matrix.M11 + vector.Z * matrix.M21 + vector.W * matrix.M31, vector.X * matrix.M02 + vector.Y * matrix.M12 + vector.Z * matrix.M22 + vector.W * matrix.M32, vector.X * matrix.M03 + vector.Y * matrix.M13 + vector.Z * matrix.M23 + vector.W * matrix.M33);
    
    /// <summary>
    /// Multiplies a DMatrix4x4  by a DMatrix4x2.
    /// </summary>
    public static DMatrix4x2 operator *(DMatrix4x4  a, DMatrix4x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20 + a.M23 * b.M30, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31, a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20 + a.M33 * b.M30, a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31);
    
    /// <summary>
    /// Multiplies a DMatrix4x4  by a DMatrix4x3.
    /// </summary>
    public static DMatrix4x3 operator *(DMatrix4x4  a, DMatrix4x3 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22 + a.M03 * b.M32, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20 + a.M23 * b.M30, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31, a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32, a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20 + a.M33 * b.M30, a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31, a.M30 * b.M02 + a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32);
    
    /// <summary>
    /// Multiplies a DMatrix4x4  by a DMatrix4x4.
    /// </summary>
    public static DMatrix4x4 operator *(DMatrix4x4  a, DMatrix4x4 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22 + a.M03 * b.M32, a.M00 * b.M03 + a.M01 * b.M13 + a.M02 * b.M23 + a.M03 * b.M33, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32, a.M10 * b.M03 + a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20 + a.M23 * b.M30, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31, a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32, a.M20 * b.M03 + a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33, a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20 + a.M33 * b.M30, a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31, a.M30 * b.M02 + a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32, a.M30 * b.M03 + a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33);
    
    /// <summary>
    /// Multiplies a DMatrix2x4 by a DMatrix4x4 .
    /// </summary>
    public static DMatrix2x4 operator *(DMatrix2x4 a, DMatrix4x4  b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22 + a.M03 * b.M32, a.M00 * b.M03 + a.M01 * b.M13 + a.M02 * b.M23 + a.M03 * b.M33, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32, a.M10 * b.M03 + a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33);
    
    /// <summary>
    /// Multiplies a DMatrix3x4 by a DMatrix4x4 .
    /// </summary>
    public static DMatrix3x4 operator *(DMatrix3x4 a, DMatrix4x4  b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22 + a.M03 * b.M32, a.M00 * b.M03 + a.M01 * b.M13 + a.M02 * b.M23 + a.M03 * b.M33, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32, a.M10 * b.M03 + a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20 + a.M23 * b.M30, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31, a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32, a.M20 * b.M03 + a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33);
    

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(DMatrix4x4  a, DMatrix4x4  b) => 
        System.Math.Abs(a.M00 - b.M00) < double.Epsilon && System.Math.Abs(a.M01 - b.M01) < double.Epsilon && System.Math.Abs(a.M02 - b.M02) < double.Epsilon && System.Math.Abs(a.M03 - b.M03) < double.Epsilon && System.Math.Abs(a.M10 - b.M10) < double.Epsilon && System.Math.Abs(a.M11 - b.M11) < double.Epsilon && System.Math.Abs(a.M12 - b.M12) < double.Epsilon && System.Math.Abs(a.M13 - b.M13) < double.Epsilon && System.Math.Abs(a.M20 - b.M20) < double.Epsilon && System.Math.Abs(a.M21 - b.M21) < double.Epsilon && System.Math.Abs(a.M22 - b.M22) < double.Epsilon && System.Math.Abs(a.M23 - b.M23) < double.Epsilon && System.Math.Abs(a.M30 - b.M30) < double.Epsilon && System.Math.Abs(a.M31 - b.M31) < double.Epsilon && System.Math.Abs(a.M32 - b.M32) < double.Epsilon && System.Math.Abs(a.M33 - b.M33) < double.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(DMatrix4x4  a, DMatrix4x4  b) => !(a == b);
}






