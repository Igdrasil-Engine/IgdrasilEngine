
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Matrices;
/// <summary>
/// Represents a 3x3 matrix of double values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DMatrix3x3  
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
    /// Initializes a new instance of the <see cref="DMatrix3x3 "/> struct.
    /// </summary>
    public DMatrix3x3 (double m00, double m01, double m02, double m10, double m11, double m12, double m20, double m21, double m22)
    {
        M00 = m00;
        M01 = m01;
        M02 = m02;
        M10 = m10;
        M11 = m11;
        M12 = m12;
        M20 = m20;
        M21 = m21;
        M22 = m22;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix3x3 "/> struct as copy of another matrix.
    /// </summary>
    public DMatrix3x3 (DMatrix3x3  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M02 = other.M02;
        M10 = other.M10;
        M11 = other.M11;
        M12 = other.M12;
        M20 = other.M20;
        M21 = other.M21;
        M22 = other.M22;
    }
    /// <summary>
    /// Identity matrix.
    /// </summary>
    public static readonly DMatrix3x3  Identity = new(1, 0, 0, 0, 1, 0, 0, 0, 1);

    /// <summary>
    /// Determinant of the matrix.
    /// </summary>
    public double Determinant {
        get {
            var a0 = new DMatrix2x2(M11, M12, M21, M22).Determinant;
            var c0 = M00 * a0;
            var a1 = -new DMatrix2x2(M10, M12, M20, M22).Determinant;
            var c1 = M01 * a1;
            var a2 = new DMatrix2x2(M10, M11, M20, M21).Determinant;
            var c2 = M02 * a2;
            return c0 + c1 + c2;
        }
    }
    /// <summary>
    /// Inverse of the matrix.
    /// </summary>
    public DMatrix3x3  Inverse {
        get {var a00 = new DMatrix2x2(M11, M12, M21, M22).Determinant;
            var c00 = M00 * a00;
            var a01 = -new DMatrix2x2(M10, M12, M20, M22).Determinant;
            var c01 = M01 * a01;
            var a02 = new DMatrix2x2(M10, M11, M20, M21).Determinant;
            var c02 = M02 * a02;
            var a10 = -new DMatrix2x2(M01, M02, M21, M22).Determinant;
            
            var a11 = new DMatrix2x2(M00, M02, M20, M22).Determinant;
            
            var a12 = -new DMatrix2x2(M00, M01, M20, M21).Determinant;
            
            var a20 = new DMatrix2x2(M01, M02, M11, M12).Determinant;
            
            var a21 = -new DMatrix2x2(M00, M02, M10, M12).Determinant;
            
            var a22 = new DMatrix2x2(M00, M01, M10, M11).Determinant;
            
            var inv = 1 / (c00 + c01 + c02);
            return new DMatrix3x3 (a00 * inv, a10 * inv, a20 * inv, a01 * inv, a11 * inv, a21 * inv, a02 * inv, a12 * inv, a22 * inv);
        }
    }
    /// <summary>
    /// Scale matrix by a scalar.
    /// </summary>
    public static void Scale(ref DMatrix3x3  matrix, double scale) {
        matrix *= new DMatrix3x3 (scale, 0, 0, 0, scale, 0, 0, 0, 1);
    }
    /// <summary> 
    /// Expands matrix to 3x3 by inserting axis for homogeneous coordinates.
    /// </summary>
    public static DMatrix4x4 Expand(DMatrix3x3  matrix) =>
        new DMatrix4x4 (matrix.M00, matrix.M01, 0, matrix.M02, matrix.M10, matrix.M11, 0, matrix.M12, 0, 0, 1, 0, matrix.M20, matrix.M21, 0, matrix.M22);
    
    
    /// <summary>
    /// Translate matrix by a vector.
    /// </summary>
    public static void Translate(ref DMatrix3x3  matrix, DVector2 translation)
    {
        matrix *= new DMatrix3x3 (1, 0, translation.X, 0, 1, translation.Y, 0, 0, 1);
    }
    /// <summary>
    /// Scale matrix by a vector.
    /// </summary>
    public static void Scale(ref DMatrix3x3  matrix, DVector2 scale) =>
        matrix *= new DMatrix3x3 (scale.X, 0, 0, 0, scale.Y, 0, 0, 0, 1);
    /// <summary>
    /// Rotates matrix.
    /// </summary>
    public static void Rotate(ref DMatrix3x3  transform, float angle) 
    {
        var cos = System.Math.Cos(angle);
        var sin = System.Math.Sin(angle);
        transform *= new DMatrix3x3 (
            cos, -sin, 0,
            sin, cos, 0,
            0, 0, 1
        );
    }

    
    
    

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public DMatrix3x3 Transpose => new(M00, M10, M20, M01, M11, M21, M02, M12, M22);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}, {M02:f4}|\n|{M10:f4}, {M11:f4}, {M12:f4}|\n|{M20:f4}, {M21:f4}, {M22:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<double>(DMatrix3x3  matrix) => new[] {matrix.M00, matrix.M01, matrix.M02, matrix.M10, matrix.M11, matrix.M12, matrix.M20, matrix.M21, matrix.M22};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static DMatrix3x3  operator +(DMatrix3x3  a, DMatrix3x3  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M02 + b.M02, a.M10 + b.M10, a.M11 + b.M11, a.M12 + b.M12, a.M20 + b.M20, a.M21 + b.M21, a.M22 + b.M22);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static DMatrix3x3  operator -(DMatrix3x3  a, DMatrix3x3  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M02 - b.M02, a.M10 - b.M10, a.M11 - b.M11, a.M12 - b.M12, a.M20 - b.M20, a.M21 - b.M21, a.M22 - b.M22);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix3x3  operator *(DMatrix3x3  matrix, double scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M22 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix3x3  operator *(double scalar, DMatrix3x3  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M22 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static DMatrix3x3  operator /(DMatrix3x3  matrix, double scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M02 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M12 / scalar, matrix.M20 / scalar, matrix.M21 / scalar, matrix.M22 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static DMatrix3x3  operator /(double scalar, DMatrix3x3  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M02, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M12, scalar / matrix.M20, scalar / matrix.M21, scalar / matrix.M22);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static DVector3 operator *(DMatrix3x3  matrix, DVector3 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y + matrix.M02 * vector.Z, matrix.M10 * vector.X + matrix.M11 * vector.Y + matrix.M12 * vector.Z, matrix.M20 * vector.X + matrix.M21 * vector.Y + matrix.M22 * vector.Z);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static DVector3 operator *(DVector3 vector, DMatrix3x3  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10 + vector.Z * matrix.M20, vector.X * matrix.M01 + vector.Y * matrix.M11 + vector.Z * matrix.M21, vector.X * matrix.M02 + vector.Y * matrix.M12 + vector.Z * matrix.M22);
    
    /// <summary>
    /// Multiplies a DMatrix3x3  by a DMatrix3x2.
    /// </summary>
    public static DMatrix3x2 operator *(DMatrix3x3  a, DMatrix3x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21);
    
    /// <summary>
    /// Multiplies a DMatrix3x3  by a DMatrix3x3.
    /// </summary>
    public static DMatrix3x3 operator *(DMatrix3x3  a, DMatrix3x3 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21, a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22);
    
    /// <summary>
    /// Multiplies a DMatrix2x3 by a DMatrix3x3 .
    /// </summary>
    public static DMatrix2x3 operator *(DMatrix2x3 a, DMatrix3x3  b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22);
    

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(DMatrix3x3  a, DMatrix3x3  b) => 
        System.Math.Abs(a.M00 - b.M00) < double.Epsilon && System.Math.Abs(a.M01 - b.M01) < double.Epsilon && System.Math.Abs(a.M02 - b.M02) < double.Epsilon && System.Math.Abs(a.M10 - b.M10) < double.Epsilon && System.Math.Abs(a.M11 - b.M11) < double.Epsilon && System.Math.Abs(a.M12 - b.M12) < double.Epsilon && System.Math.Abs(a.M20 - b.M20) < double.Epsilon && System.Math.Abs(a.M21 - b.M21) < double.Epsilon && System.Math.Abs(a.M22 - b.M22) < double.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(DMatrix3x3  a, DMatrix3x3  b) => !(a == b);
}






