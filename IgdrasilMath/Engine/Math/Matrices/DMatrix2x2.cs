
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Math.Vectors;


namespace IgdrasilEngine.Engine.Math.Matrices;
/// <summary>
/// Represents a 2x2 matrix of double values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct DMatrix2x2  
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
    /// Initializes a new instance of the <see cref="DMatrix2x2 "/> struct.
    /// </summary>
    public DMatrix2x2 (double m00, double m01, double m10, double m11)
    {
        M00 = m00;
        M01 = m01;
        M10 = m10;
        M11 = m11;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="DMatrix2x2 "/> struct as copy of another matrix.
    /// </summary>
    public DMatrix2x2 (DMatrix2x2  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M10 = other.M10;
        M11 = other.M11;
    }
    /// <summary>
    /// Identity matrix.
    /// </summary>
    public static readonly DMatrix2x2  Identity = new(1, 0, 0, 1);

    /// <summary>
    /// Determinant of the matrix.
    /// </summary>
    public double Determinant {
        get {
            return M00 * M11 - M01 * M10;
        }
    }
    /// <summary>
    /// Inverse of the matrix.
    /// </summary>
    public DMatrix2x2  Inverse {
        get {var det = Determinant;
            if (det == 0)
                throw new InvalidOperationException("Matrix is not invertible.");
            return new DMatrix2x2 (
                M11 / det, -M01 / det,
                -M10 / det, M00 / det
            );
        }
    }
    /// <summary>
    /// Scale matrix by a scalar.
    /// </summary>
    public static void Scale(ref DMatrix2x2  matrix, double scale) {
        matrix *= new DMatrix2x2 (scale, 0, 0, 1);
    }
    /// <summary> 
    /// Expands matrix to 2x2 by inserting axis for homogeneous coordinates.
    /// </summary>
    public static DMatrix3x3 Expand(DMatrix2x2  matrix) =>
        new DMatrix3x3 (matrix.M00, 0, matrix.M01, 0, 1, 0, matrix.M10, 0, matrix.M11);
    
    
    

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public DMatrix2x2 Transpose => new(M00, M10, M01, M11);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}|\n|{M10:f4}, {M11:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<double>(DMatrix2x2  matrix) => new[] {matrix.M00, matrix.M01, matrix.M10, matrix.M11};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static DMatrix2x2  operator +(DMatrix2x2  a, DMatrix2x2  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M10 + b.M10, a.M11 + b.M11);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static DMatrix2x2  operator -(DMatrix2x2  a, DMatrix2x2  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M10 - b.M10, a.M11 - b.M11);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix2x2  operator *(DMatrix2x2  matrix, double scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static DMatrix2x2  operator *(double scalar, DMatrix2x2  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static DMatrix2x2  operator /(DMatrix2x2  matrix, double scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M10 / scalar, matrix.M11 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static DMatrix2x2  operator /(double scalar, DMatrix2x2  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M10, scalar / matrix.M11);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static DVector2 operator *(DMatrix2x2  matrix, DVector2 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y, matrix.M10 * vector.X + matrix.M11 * vector.Y);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static DVector2 operator *(DVector2 vector, DMatrix2x2  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10, vector.X * matrix.M01 + vector.Y * matrix.M11);
    
    /// <summary>
    /// Multiplies a DMatrix2x2  by a DMatrix2x2.
    /// </summary>
    public static DMatrix2x2 operator *(DMatrix2x2  a, DMatrix2x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11);

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(DMatrix2x2  a, DMatrix2x2  b) => 
        System.Math.Abs(a.M00 - b.M00) < double.Epsilon && System.Math.Abs(a.M01 - b.M01) < double.Epsilon && System.Math.Abs(a.M10 - b.M10) < double.Epsilon && System.Math.Abs(a.M11 - b.M11) < double.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(DMatrix2x2  a, DMatrix2x2  b) => !(a == b);
}






