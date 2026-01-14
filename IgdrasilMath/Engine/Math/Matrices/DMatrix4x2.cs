
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Matrices;
/// <summary>
/// Represents a 4x2 matrix of double values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DMatrix4x2  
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
    /// The element at row 1, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M10;
    
    /// <summary>
    /// The element at row 1, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M11;
    
    /// <summary>
    /// The element at row 2, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M20;
    
    /// <summary>
    /// The element at row 2, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M21;
    
    /// <summary>
    /// The element at row 3, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public double M30;
    
    /// <summary>
    /// The element at row 3, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public double M31;
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix4x2 "/> struct.
    /// </summary>
    public DMatrix4x2 (double m00, double m01, double m10, double m11, double m20, double m21, double m30, double m31)
    {
        M00 = m00;
        M01 = m01;
        M10 = m10;
        M11 = m11;
        M20 = m20;
        M21 = m21;
        M30 = m30;
        M31 = m31;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix4x2 "/> struct as copy of another matrix.
    /// </summary>
    public DMatrix4x2 (DMatrix4x2  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M10 = other.M10;
        M11 = other.M11;
        M20 = other.M20;
        M21 = other.M21;
        M30 = other.M30;
        M31 = other.M31;
    }

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public DMatrix2x4 Transpose => new(M00, M10, M20, M30, M01, M11, M21, M31);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}|\n|{M10:f4}, {M11:f4}|\n|{M20:f4}, {M21:f4}|\n|{M30:f4}, {M31:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<double>(DMatrix4x2  matrix) => new[] {matrix.M00, matrix.M01, matrix.M10, matrix.M11, matrix.M20, matrix.M21, matrix.M30, matrix.M31};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static DMatrix4x2  operator +(DMatrix4x2  a, DMatrix4x2  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M10 + b.M10, a.M11 + b.M11, a.M20 + b.M20, a.M21 + b.M21, a.M30 + b.M30, a.M31 + b.M31);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static DMatrix4x2  operator -(DMatrix4x2  a, DMatrix4x2  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M10 - b.M10, a.M11 - b.M11, a.M20 - b.M20, a.M21 - b.M21, a.M30 - b.M30, a.M31 - b.M31);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix4x2  operator *(DMatrix4x2  matrix, double scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M30 * scalar, matrix.M31 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix4x2  operator *(double scalar, DMatrix4x2  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M30 * scalar, matrix.M31 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static DMatrix4x2  operator /(DMatrix4x2  matrix, double scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M20 / scalar, matrix.M21 / scalar, matrix.M30 / scalar, matrix.M31 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static DMatrix4x2  operator /(double scalar, DMatrix4x2  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M20, scalar / matrix.M21, scalar / matrix.M30, scalar / matrix.M31);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static DVector4 operator *(DMatrix4x2  matrix, DVector2 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y, matrix.M10 * vector.X + matrix.M11 * vector.Y, matrix.M20 * vector.X + matrix.M21 * vector.Y, matrix.M30 * vector.X + matrix.M31 * vector.Y);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static DVector2 operator *(DVector4 vector, DMatrix4x2  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10 + vector.Z * matrix.M20 + vector.W * matrix.M30, vector.X * matrix.M01 + vector.Y * matrix.M11 + vector.Z * matrix.M21 + vector.W * matrix.M31);
    
    /// <summary>
    /// Multiplies a DMatrix4x2  by a DMatrix2x2.
    /// </summary>
    public static DMatrix4x2 operator *(DMatrix4x2  a, DMatrix2x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M30 * b.M00 + a.M31 * b.M10, a.M30 * b.M01 + a.M31 * b.M11);
    
    /// <summary>
    /// Multiplies a DMatrix4x2  by a DMatrix2x3.
    /// </summary>
    public static DMatrix4x3 operator *(DMatrix4x2  a, DMatrix2x3 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M20 * b.M02 + a.M21 * b.M12, a.M30 * b.M00 + a.M31 * b.M10, a.M30 * b.M01 + a.M31 * b.M11, a.M30 * b.M02 + a.M31 * b.M12);
    
    /// <summary>
    /// Multiplies a DMatrix4x2  by a DMatrix2x4.
    /// </summary>
    public static DMatrix4x4 operator *(DMatrix4x2  a, DMatrix2x4 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M00 * b.M03 + a.M01 * b.M13, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M10 * b.M03 + a.M11 * b.M13, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M20 * b.M02 + a.M21 * b.M12, a.M20 * b.M03 + a.M21 * b.M13, a.M30 * b.M00 + a.M31 * b.M10, a.M30 * b.M01 + a.M31 * b.M11, a.M30 * b.M02 + a.M31 * b.M12, a.M30 * b.M03 + a.M31 * b.M13);

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(DMatrix4x2  a, DMatrix4x2  b) => 
        System.Math.Abs(a.M00 - b.M00) < double.Epsilon && System.Math.Abs(a.M01 - b.M01) < double.Epsilon && System.Math.Abs(a.M10 - b.M10) < double.Epsilon && System.Math.Abs(a.M11 - b.M11) < double.Epsilon && System.Math.Abs(a.M20 - b.M20) < double.Epsilon && System.Math.Abs(a.M21 - b.M21) < double.Epsilon && System.Math.Abs(a.M30 - b.M30) < double.Epsilon && System.Math.Abs(a.M31 - b.M31) < double.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(DMatrix4x2  a, DMatrix4x2  b) => !(a == b);
}






