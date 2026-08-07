
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Matrices;
/// <summary>
/// Represents a 3x2 matrix of float values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FMatrix3x2  
{
    /// <summary>
    /// The element at row 0, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M00;
    
    /// <summary>
    /// The element at row 0, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M01;
    
    /// <summary>
    /// The element at row 1, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M10;
    
    /// <summary>
    /// The element at row 1, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M11;
    
    /// <summary>
    /// The element at row 2, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M20;
    
    /// <summary>
    /// The element at row 2, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M21;
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix3x2 "/> struct.
    /// </summary>
    public FMatrix3x2 (float m00, float m01, float m10, float m11, float m20, float m21)
    {
        M00 = m00;
        M01 = m01;
        M10 = m10;
        M11 = m11;
        M20 = m20;
        M21 = m21;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix3x2 "/> struct as copy of another matrix.
    /// </summary>
    public FMatrix3x2 (FMatrix3x2  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M10 = other.M10;
        M11 = other.M11;
        M20 = other.M20;
        M21 = other.M21;
    }

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public FMatrix2x3 Transpose => new(M00, M10, M20, M01, M11, M21);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}|\n|{M10:f4}, {M11:f4}|\n|{M20:f4}, {M21:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<float>(FMatrix3x2  matrix) => new[] {matrix.M00, matrix.M01, matrix.M10, matrix.M11, matrix.M20, matrix.M21};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static FMatrix3x2  operator +(FMatrix3x2  a, FMatrix3x2  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M10 + b.M10, a.M11 + b.M11, a.M20 + b.M20, a.M21 + b.M21);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static FMatrix3x2  operator -(FMatrix3x2  a, FMatrix3x2  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M10 - b.M10, a.M11 - b.M11, a.M20 - b.M20, a.M21 - b.M21);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix3x2  operator *(FMatrix3x2  matrix, float scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M20 * scalar, matrix.M21 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix3x2  operator *(float scalar, FMatrix3x2  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M20 * scalar, matrix.M21 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static FMatrix3x2  operator /(FMatrix3x2  matrix, float scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M20 / scalar, matrix.M21 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static FMatrix3x2  operator /(float scalar, FMatrix3x2  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M20, scalar / matrix.M21);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static FVector3 operator *(FMatrix3x2  matrix, FVector2 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y, matrix.M10 * vector.X + matrix.M11 * vector.Y, matrix.M20 * vector.X + matrix.M21 * vector.Y);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static FVector2 operator *(FVector3 vector, FMatrix3x2  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10 + vector.Z * matrix.M20, vector.X * matrix.M01 + vector.Y * matrix.M11 + vector.Z * matrix.M21);
    
    /// <summary>
    /// Multiplies a FMatrix3x2  by a FMatrix2x2.
    /// </summary>
    public static FMatrix3x2 operator *(FMatrix3x2  a, FMatrix2x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11);
    
    /// <summary>
    /// Multiplies a FMatrix3x2  by a FMatrix2x3.
    /// </summary>
    public static FMatrix3x3 operator *(FMatrix3x2  a, FMatrix2x3 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M20 * b.M02 + a.M21 * b.M12);

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(FMatrix3x2  a, FMatrix3x2  b) => 
        MathF.Abs(a.M00 - b.M00) < float.Epsilon && MathF.Abs(a.M01 - b.M01) < float.Epsilon && MathF.Abs(a.M10 - b.M10) < float.Epsilon && MathF.Abs(a.M11 - b.M11) < float.Epsilon && MathF.Abs(a.M20 - b.M20) < float.Epsilon && MathF.Abs(a.M21 - b.M21) < float.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(FMatrix3x2  a, FMatrix3x2  b) => !(a == b);
}






