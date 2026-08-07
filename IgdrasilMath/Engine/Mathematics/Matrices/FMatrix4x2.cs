
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Matrices;
/// <summary>
/// Represents a 4x2 matrix of float values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FMatrix4x2  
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
    /// The element at row 3, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M30;
    
    /// <summary>
    /// The element at row 3, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M31;
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix4x2 "/> struct.
    /// </summary>
    public FMatrix4x2 (float m00, float m01, float m10, float m11, float m20, float m21, float m30, float m31)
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
    /// Initializes a new instance of the <see cref="FMatrix4x2 "/> struct as copy of another matrix.
    /// </summary>
    public FMatrix4x2 (FMatrix4x2  other)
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
    public FMatrix2x4 Transpose => new(M00, M10, M20, M30, M01, M11, M21, M31);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}|\n|{M10:f4}, {M11:f4}|\n|{M20:f4}, {M21:f4}|\n|{M30:f4}, {M31:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<float>(FMatrix4x2  matrix) => new[] {matrix.M00, matrix.M01, matrix.M10, matrix.M11, matrix.M20, matrix.M21, matrix.M30, matrix.M31};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static FMatrix4x2  operator +(FMatrix4x2  a, FMatrix4x2  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M10 + b.M10, a.M11 + b.M11, a.M20 + b.M20, a.M21 + b.M21, a.M30 + b.M30, a.M31 + b.M31);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static FMatrix4x2  operator -(FMatrix4x2  a, FMatrix4x2  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M10 - b.M10, a.M11 - b.M11, a.M20 - b.M20, a.M21 - b.M21, a.M30 - b.M30, a.M31 - b.M31);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix4x2  operator *(FMatrix4x2  matrix, float scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M30 * scalar, matrix.M31 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix4x2  operator *(float scalar, FMatrix4x2  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M30 * scalar, matrix.M31 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static FMatrix4x2  operator /(FMatrix4x2  matrix, float scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M20 / scalar, matrix.M21 / scalar, matrix.M30 / scalar, matrix.M31 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static FMatrix4x2  operator /(float scalar, FMatrix4x2  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M20, scalar / matrix.M21, scalar / matrix.M30, scalar / matrix.M31);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static FVector4 operator *(FMatrix4x2  matrix, FVector2 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y, matrix.M10 * vector.X + matrix.M11 * vector.Y, matrix.M20 * vector.X + matrix.M21 * vector.Y, matrix.M30 * vector.X + matrix.M31 * vector.Y);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static FVector2 operator *(FVector4 vector, FMatrix4x2  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10 + vector.Z * matrix.M20 + vector.W * matrix.M30, vector.X * matrix.M01 + vector.Y * matrix.M11 + vector.Z * matrix.M21 + vector.W * matrix.M31);
    
    /// <summary>
    /// Multiplies a FMatrix4x2  by a FMatrix2x2.
    /// </summary>
    public static FMatrix4x2 operator *(FMatrix4x2  a, FMatrix2x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M30 * b.M00 + a.M31 * b.M10, a.M30 * b.M01 + a.M31 * b.M11);
    
    /// <summary>
    /// Multiplies a FMatrix4x2  by a FMatrix2x3.
    /// </summary>
    public static FMatrix4x3 operator *(FMatrix4x2  a, FMatrix2x3 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M20 * b.M02 + a.M21 * b.M12, a.M30 * b.M00 + a.M31 * b.M10, a.M30 * b.M01 + a.M31 * b.M11, a.M30 * b.M02 + a.M31 * b.M12);
    
    /// <summary>
    /// Multiplies a FMatrix4x2  by a FMatrix2x4.
    /// </summary>
    public static FMatrix4x4 operator *(FMatrix4x2  a, FMatrix2x4 b) => new(a.M00 * b.M00 + a.M01 * b.M10, a.M00 * b.M01 + a.M01 * b.M11, a.M00 * b.M02 + a.M01 * b.M12, a.M00 * b.M03 + a.M01 * b.M13, a.M10 * b.M00 + a.M11 * b.M10, a.M10 * b.M01 + a.M11 * b.M11, a.M10 * b.M02 + a.M11 * b.M12, a.M10 * b.M03 + a.M11 * b.M13, a.M20 * b.M00 + a.M21 * b.M10, a.M20 * b.M01 + a.M21 * b.M11, a.M20 * b.M02 + a.M21 * b.M12, a.M20 * b.M03 + a.M21 * b.M13, a.M30 * b.M00 + a.M31 * b.M10, a.M30 * b.M01 + a.M31 * b.M11, a.M30 * b.M02 + a.M31 * b.M12, a.M30 * b.M03 + a.M31 * b.M13);

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(FMatrix4x2  a, FMatrix4x2  b) => 
        MathF.Abs(a.M00 - b.M00) < float.Epsilon && MathF.Abs(a.M01 - b.M01) < float.Epsilon && MathF.Abs(a.M10 - b.M10) < float.Epsilon && MathF.Abs(a.M11 - b.M11) < float.Epsilon && MathF.Abs(a.M20 - b.M20) < float.Epsilon && MathF.Abs(a.M21 - b.M21) < float.Epsilon && MathF.Abs(a.M30 - b.M30) < float.Epsilon && MathF.Abs(a.M31 - b.M31) < float.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(FMatrix4x2  a, FMatrix4x2  b) => !(a == b);
}






