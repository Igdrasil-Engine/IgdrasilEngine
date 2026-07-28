
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Matrices;
/// <summary>
/// Represents a 2x3 matrix of float values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FMatrix2x3  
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
    /// The element at row 0, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public float M02;
    
    /// <summary>
    /// The element at row 1, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M10;
    
    /// <summary>
    /// The element at row 1, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M11;
    
    /// <summary>
    /// The element at row 1, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public float M12;
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix2x3 "/> struct.
    /// </summary>
    public FMatrix2x3 (float m00, float m01, float m02, float m10, float m11, float m12)
    {
        M00 = m00;
        M01 = m01;
        M02 = m02;
        M10 = m10;
        M11 = m11;
        M12 = m12;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix2x3 "/> struct as copy of another matrix.
    /// </summary>
    public FMatrix2x3 (FMatrix2x3  other)
    {
        M00 = other.M00;
        M01 = other.M01;
        M02 = other.M02;
        M10 = other.M10;
        M11 = other.M11;
        M12 = other.M12;
    }

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public FMatrix3x2 Transpose => new(M00, M10, M01, M11, M02, M12);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}, {M02:f4}|\n|{M10:f4}, {M11:f4}, {M12:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<float>(FMatrix2x3  matrix) => new[] {matrix.M00, matrix.M01, matrix.M02, matrix.M10, matrix.M11, matrix.M12};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static FMatrix2x3  operator +(FMatrix2x3  a, FMatrix2x3  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M02 + b.M02, a.M10 + b.M10, a.M11 + b.M11, a.M12 + b.M12);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static FMatrix2x3  operator -(FMatrix2x3  a, FMatrix2x3  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M02 - b.M02, a.M10 - b.M10, a.M11 - b.M11, a.M12 - b.M12);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix2x3  operator *(FMatrix2x3  matrix, float scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix2x3  operator *(float scalar, FMatrix2x3  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static FMatrix2x3  operator /(FMatrix2x3  matrix, float scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M02 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M12 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static FMatrix2x3  operator /(float scalar, FMatrix2x3  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M02, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M12);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static FVector2 operator *(FMatrix2x3  matrix, FVector3 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y + matrix.M02 * vector.Z, matrix.M10 * vector.X + matrix.M11 * vector.Y + matrix.M12 * vector.Z);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static FVector3 operator *(FVector2 vector, FMatrix2x3  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10, vector.X * matrix.M01 + vector.Y * matrix.M11, vector.X * matrix.M02 + vector.Y * matrix.M12);
    
    /// <summary>
    /// Multiplies a FMatrix2x3  by a FMatrix3x2.
    /// </summary>
    public static FMatrix2x2 operator *(FMatrix2x3  a, FMatrix3x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21);
    
    /// <summary>
    /// Multiplies a FMatrix2x2 by a FMatrix2x3 .
    /// </summary>
    public static FMatrix2x3 operator *(FMatrix2x2 a, FMatrix2x3  b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12);
    

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(FMatrix2x3  a, FMatrix2x3  b) => 
        MathF.Abs(a.M00 - b.M00) < float.Epsilon && MathF.Abs(a.M01 - b.M01) < float.Epsilon && MathF.Abs(a.M02 - b.M02) < float.Epsilon && MathF.Abs(a.M10 - b.M10) < float.Epsilon && MathF.Abs(a.M11 - b.M11) < float.Epsilon && MathF.Abs(a.M12 - b.M12) < float.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(FMatrix2x3  a, FMatrix2x3  b) => !(a == b);
}






