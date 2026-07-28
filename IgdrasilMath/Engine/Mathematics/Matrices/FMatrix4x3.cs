
using System.Runtime.InteropServices;

using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Mathematics.Matrices;
/// <summary>
/// Represents a 4x3 matrix of float values.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct FMatrix4x3  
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
    /// The element at row 2, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M20;
    
    /// <summary>
    /// The element at row 2, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M21;
    
    /// <summary>
    /// The element at row 2, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public float M22;
    
    /// <summary>
    /// The element at row 3, column 0.
    /// </summary>
    [SerializableField, ShowInInspector] public float M30;
    
    /// <summary>
    /// The element at row 3, column 1.
    /// </summary>
    [SerializableField, ShowInInspector] public float M31;
    
    /// <summary>
    /// The element at row 3, column 2.
    /// </summary>
    [SerializableField, ShowInInspector] public float M32;
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix4x3 "/> struct.
    /// </summary>
    public FMatrix4x3 (float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22, float m30, float m31, float m32)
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
        M30 = m30;
        M31 = m31;
        M32 = m32;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="FMatrix4x3 "/> struct as copy of another matrix.
    /// </summary>
    public FMatrix4x3 (FMatrix4x3  other)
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
        M30 = other.M30;
        M31 = other.M31;
        M32 = other.M32;
    }

    /// <summary>
    /// Transposes this matrix.
    /// </summary>
    public FMatrix3x4 Transpose => new(M00, M10, M20, M30, M01, M11, M21, M31, M02, M12, M22, M32);

    /// <summary>
    /// Returns a string representation of the matrix.
    /// </summary>
    public override string ToString() {
        return $"|{M00:f4}, {M01:f4}, {M02:f4}|\n|{M10:f4}, {M11:f4}, {M12:f4}|\n|{M20:f4}, {M21:f4}, {M22:f4}|\n|{M30:f4}, {M31:f4}, {M32:f4}|\n";
    }

    /// <summary>
    /// Returns matrix as ReadOnlySpan.
    /// </summary>
    public static implicit operator ReadOnlySpan<float>(FMatrix4x3  matrix) => new[] {matrix.M00, matrix.M01, matrix.M02, matrix.M10, matrix.M11, matrix.M12, matrix.M20, matrix.M21, matrix.M22, matrix.M30, matrix.M31, matrix.M32};
    
    /// <summary>
    /// Adds two matrices.
    /// </summary>
    public static FMatrix4x3  operator +(FMatrix4x3  a, FMatrix4x3  b) => new (a.M00 + b.M00, a.M01 + b.M01, a.M02 + b.M02, a.M10 + b.M10, a.M11 + b.M11, a.M12 + b.M12, a.M20 + b.M20, a.M21 + b.M21, a.M22 + b.M22, a.M30 + b.M30, a.M31 + b.M31, a.M32 + b.M32);
    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    public static FMatrix4x3  operator -(FMatrix4x3  a, FMatrix4x3  b) => new(a.M00 - b.M00, a.M01 - b.M01, a.M02 - b.M02, a.M10 - b.M10, a.M11 - b.M11, a.M12 - b.M12, a.M20 - b.M20, a.M21 - b.M21, a.M22 - b.M22, a.M30 - b.M30, a.M31 - b.M31, a.M32 - b.M32);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix4x3  operator *(FMatrix4x3  matrix, float scalar) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M22 * scalar, matrix.M30 * scalar, matrix.M31 * scalar, matrix.M32 * scalar);
    /// <summary>
    /// Multiplies matrix by a scalar.
    /// </summary>
    public static FMatrix4x3  operator *(float scalar, FMatrix4x3  matrix) => new(matrix.M00 * scalar, matrix.M01 * scalar, matrix.M02 * scalar, matrix.M10 * scalar, matrix.M11 * scalar, matrix.M12 * scalar, matrix.M20 * scalar, matrix.M21 * scalar, matrix.M22 * scalar, matrix.M30 * scalar, matrix.M31 * scalar, matrix.M32 * scalar);
    /// <summary>
    /// Divides matrix by a scalar.
    /// </summary>
    public static FMatrix4x3  operator /(FMatrix4x3  matrix, float scalar) => new(matrix.M00 / scalar, matrix.M01 / scalar, matrix.M02 / scalar, matrix.M10 / scalar, matrix.M11 / scalar, matrix.M12 / scalar, matrix.M20 / scalar, matrix.M21 / scalar, matrix.M22 / scalar, matrix.M30 / scalar, matrix.M31 / scalar, matrix.M32 / scalar);
    /// <summary>
    /// Divides scalar by a matrix.
    /// </summary>
    public static FMatrix4x3  operator /(float scalar, FMatrix4x3  matrix) => new(scalar / matrix.M00, scalar / matrix.M01, scalar / matrix.M02, scalar / matrix.M10, scalar / matrix.M11, scalar / matrix.M12, scalar / matrix.M20, scalar / matrix.M21, scalar / matrix.M22, scalar / matrix.M30, scalar / matrix.M31, scalar / matrix.M32);
    /// <summary>
    /// Multiplies matrix by vector.
    /// </summary>
    public static FVector4 operator *(FMatrix4x3  matrix, FVector3 vector) => new(matrix.M00 * vector.X + matrix.M01 * vector.Y + matrix.M02 * vector.Z, matrix.M10 * vector.X + matrix.M11 * vector.Y + matrix.M12 * vector.Z, matrix.M20 * vector.X + matrix.M21 * vector.Y + matrix.M22 * vector.Z, matrix.M30 * vector.X + matrix.M31 * vector.Y + matrix.M32 * vector.Z);
    /// <summary>
    /// Multiplies vector by matrix.
    /// </summary>
    public static FVector3 operator *(FVector4 vector, FMatrix4x3  matrix) => new(vector.X * matrix.M00 + vector.Y * matrix.M10 + vector.Z * matrix.M20 + vector.W * matrix.M30, vector.X * matrix.M01 + vector.Y * matrix.M11 + vector.Z * matrix.M21 + vector.W * matrix.M31, vector.X * matrix.M02 + vector.Y * matrix.M12 + vector.Z * matrix.M22 + vector.W * matrix.M32);
    
    /// <summary>
    /// Multiplies a FMatrix4x3  by a FMatrix3x2.
    /// </summary>
    public static FMatrix4x2 operator *(FMatrix4x3  a, FMatrix3x2 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21, a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20, a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21);
    
    /// <summary>
    /// Multiplies a FMatrix4x3  by a FMatrix3x3.
    /// </summary>
    public static FMatrix4x3 operator *(FMatrix4x3  a, FMatrix3x3 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21, a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22, a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20, a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21, a.M30 * b.M02 + a.M31 * b.M12 + a.M32 * b.M22);
    
    /// <summary>
    /// Multiplies a FMatrix4x3  by a FMatrix3x4.
    /// </summary>
    public static FMatrix4x4 operator *(FMatrix4x3  a, FMatrix3x4 b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22, a.M00 * b.M03 + a.M01 * b.M13 + a.M02 * b.M23, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22, a.M10 * b.M03 + a.M11 * b.M13 + a.M12 * b.M23, a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20, a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21, a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22, a.M20 * b.M03 + a.M21 * b.M13 + a.M22 * b.M23, a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20, a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21, a.M30 * b.M02 + a.M31 * b.M12 + a.M32 * b.M22, a.M30 * b.M03 + a.M31 * b.M13 + a.M32 * b.M23);
    
    /// <summary>
    /// Multiplies a FMatrix2x4 by a FMatrix4x3 .
    /// </summary>
    public static FMatrix2x3 operator *(FMatrix2x4 a, FMatrix4x3  b) => new(a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30, a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31, a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22 + a.M03 * b.M32, a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30, a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31, a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32);
    

    /// <summary>
    /// Checks if two matrices are equal.
    /// </summary>
    public static bool operator ==(FMatrix4x3  a, FMatrix4x3  b) => 
        MathF.Abs(a.M00 - b.M00) < float.Epsilon && MathF.Abs(a.M01 - b.M01) < float.Epsilon && MathF.Abs(a.M02 - b.M02) < float.Epsilon && MathF.Abs(a.M10 - b.M10) < float.Epsilon && MathF.Abs(a.M11 - b.M11) < float.Epsilon && MathF.Abs(a.M12 - b.M12) < float.Epsilon && MathF.Abs(a.M20 - b.M20) < float.Epsilon && MathF.Abs(a.M21 - b.M21) < float.Epsilon && MathF.Abs(a.M22 - b.M22) < float.Epsilon && MathF.Abs(a.M30 - b.M30) < float.Epsilon && MathF.Abs(a.M31 - b.M31) < float.Epsilon && MathF.Abs(a.M32 - b.M32) < float.Epsilon;

    /// <summary>
    /// Checks if two matrices are not equal.
    /// </summary>
    public static bool operator !=(FMatrix4x3  a, FMatrix4x3  b) => !(a == b);
}






