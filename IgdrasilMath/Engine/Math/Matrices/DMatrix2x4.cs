
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Matrices;
/// <summary>
/// Represents a 2x4 matrix of double values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DMatrix2x4  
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
    /// Initializes a new instance of the <see cref="DMatrix2x4 "/> struct.
    /// </summary>
    public DMatrix2x4 (double m00, double m01, double m02, double m03, double m10, double m11, double m12, double m13)
    {
        M00 = m00;
        M01 = m01;
        M02 = m02;
        M03 = m03;
        M10 = m10;
        M11 = m11;
        M12 = m12;
        M13 = m13;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix2x4 "/> struct as copy of another matrix.
    /// </summary>
    public DMatrix2x4 (DMatrix2x4  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M02 = other.M02;
        M03 = other.M03;
        M10 = other.M10;
        M11 = other.M11;
        M12 = other.M12;
        M13 = other.M13;
    }

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public DMatrix4x2 Transpose => new(M00, M10, M01, M11, M02, M12, M03, M13);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}, {M02:f4}, {M03:f4}|\n|{M10:f4}, {M11:f4}, {M12:f4}, {M13:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<double>(DMatrix2x4  matrix) => new[] {matrix.M00, matrix.M01, matrix.M02, matrix.M03, matrix.M10, matrix.M11, matrix.M12, matrix.M13};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static DMatrix2x4  operator +(DMatrix2x4  a, DMatrix2x4  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M02 + b.M02, a.M03 + b.M03, a.M10 + b.M10, a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static DMatrix2x4  operator -(DMatrix2x4  a, DMatrix2x4  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M02 - b.M02, a.M03 - b.M03, a.M10 - b.M10, a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix2x4  operator *(DMatrix2x4  matrix, double scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M03 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix2x4  operator *(double scalar, DMatrix2x4  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M03 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static DMatrix2x4  operator /(DMatrix2x4  matrix, double scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M02 / scalar, matrix.M03 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static DMatrix2x4  operator /(double scalar, DMatrix2x4  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M02, scalar / matrix.M03, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M12, scalar / matrix.M13);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static DVector2 operator *(DMatrix2x4  matrix, DVector4 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y + matrix.M02 * vector.Z + matrix.M03 * vector.W, matrix.M10 * vector.X + matrix.M11 * vector.Y + matrix.M12 * vector.Z + matrix.M13 * vector.W);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static DVector4 operator *(DVector2 vector, DMatrix2x4  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10, vector.X * matrix.M01 + vector.Y * matrix.M11, vector.X * matrix.M02 + vector.Y * matrix.M12, vector.X * matrix.M03 + vector.Y * matrix.M13);
    
    /// <summary>
    /// Multiplies a DMatrix2x4  by a DMatrix4x2.
    /// </summary>
    public static DMatrix2x2 operator *(DMatrix2x4  a, DMatrix4x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31);
    
    /// <summary>
    /// Multiplies a DMatrix2x2 by a DMatrix2x4 .
    /// </summary>
    public static DMatrix2x4 operator *(DMatrix2x2 a, DMatrix2x4  b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M00 * b.M03 + a.M01 * b.M13, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M10 * b.M03 + a.M11 * b.M13);
    
    /// <summary>
    /// Multiplies a DMatrix3x2 by a DMatrix2x4 .
    /// </summary>
    public static DMatrix3x4 operator *(DMatrix3x2 a, DMatrix2x4  b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M00 * b.M03 + a.M01 * b.M13, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M10 * b.M03 + a.M11 * b.M13, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M20 * b.M02 + a.M21 * b.M12, a.M20 * b.M03 + a.M21 * b.M13);
    

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(DMatrix2x4  a, DMatrix2x4  b) => 
        System.Math.Abs(a.M00 - b.M00) < double.Epsilon && System.Math.Abs(a.M01 - b.M01) < double.Epsilon && System.Math.Abs(a.M02 - b.M02) < double.Epsilon && System.Math.Abs(a.M03 - b.M03) < double.Epsilon && System.Math.Abs(a.M10 - b.M10) < double.Epsilon && System.Math.Abs(a.M11 - b.M11) < double.Epsilon && System.Math.Abs(a.M12 - b.M12) < double.Epsilon && System.Math.Abs(a.M13 - b.M13) < double.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(DMatrix2x4  a, DMatrix2x4  b) => !(a == b);
}






