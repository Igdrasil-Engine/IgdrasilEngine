using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[Serializable]
public struct Matrix3x3
{
	[SerializableField, ShowInInspector] public readonly float M11;
	[SerializableField, ShowInInspector] public readonly float M12;
	[SerializableField, ShowInInspector] public readonly float M13;
	[SerializableField, ShowInInspector] public readonly float M21;
	[SerializableField, ShowInInspector] public readonly float M22;
	[SerializableField, ShowInInspector] public readonly float M23;
	[SerializableField, ShowInInspector] public readonly float M31;
	[SerializableField, ShowInInspector] public readonly float M32;
	[SerializableField, ShowInInspector] public readonly float M33;

	public Matrix3x3(
		float m11, float m12, float m13, 
		float m21, float m22, float m23, 
		float m31, float m32, float m33) {
		M11 = m11;
		M12 = m12;
		M13 = m13;
		M21 = m21;
		M22 = m22;
		M23 = m23;
		M31 = m31;
		M32 = m32;
		M33 = m33;
	}

	public Matrix3x3(float value) : this(
		value, value, value,
		value, value, value,
		value, value, value)
	{}
	public Matrix3x3(Matrix3x3 original) : this(
		original.M11, original.M12, original.M13,
		original.M21, original.M22, original.M23,
		original.M31, original.M32, original.M33)
	{}
	public Matrix3x3 Transpose => new (
		M11, M21, M31, 
		M12, M22, M32, 
		M13, M23, M33
	);

	public static Matrix3x3 Identity => new(
		1, 0, 0,
		0, 1, 0,
		0, 0, 1
	);
	
	public static Matrix3x3 operator +(Matrix3x3 a, Matrix3x3 b)
	{
		return new Matrix3x3(
			a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13, 
			a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23, 
			a.M31 + b.M31, a.M32 + b.M32, a.M33 + b.M33
		);
	}

	public static Matrix3x3 operator -(Matrix3x3 a, Matrix3x3 b)
	{
		return new Matrix3x3(
			a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13, 
			a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23, 
			a.M31 - b.M31, a.M32 - b.M32, a.M33 - b.M33
		);
	}
	public static Vector3 operator *(Matrix3x3 a, Vector3 b)
	{
		return new Vector3(
			a.M11 * b.X + a.M12 * b.Y + a.M13 * b.Z,
			a.M21 * b.X + a.M22 * b.Y + a.M23 * b.Z,
			a.M31 * b.X + a.M32 * b.Y + a.M33 * b.Z
		);
	}
	public static Matrix2x3 operator *(Matrix3x3 a, Matrix2x3 b)
	{
		return new Matrix2x3(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
			a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31,
			a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32
		);
	}

	public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)
	{
		return new Matrix3x3(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33,
			a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31,
			a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32,
			a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33
		);
	}

	public static Matrix4x3 operator *(Matrix3x3 a, Matrix4x3 b)
	{
		return new Matrix4x3(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33,
			a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33,
			a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34,
			a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31,
			a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32,
			a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33,
			a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34
		);
	}
	
	
	 public static void Translate(ref Matrix3x3 transform, Vector2 shift)
    {
        transform *= new Matrix3x3(
            1, 0, shift.X,
            0, 1, shift.Y,
            0, 0, 1);
    }
    public static void Scale(ref Matrix3x3 transform, float scale)
    {
        transform *= new Matrix3x3(
            scale,   0,       0,
            0,       scale,   0,
            0,       0,       1);
    }
    public static void Scale(ref Matrix3x3 transform, float scale, Vector2 center)
    {
        transform *= new Matrix3x3(
            scale,   0,       center.X * (1 - scale),
            0,       scale,   center.Y * (1 - scale),
            0,       0,       1);
    }
    public static void Scale(ref Matrix3x3 transform, Vector2 scale)
    {
        transform *= new Matrix3x3(
            scale.X, 0,       0,
            0,       scale.Y, 0,
            0,       0,       1);
    }
    public static void Scale(ref Matrix3x3 transform, Vector2 scale, Vector2 center)
    {
        transform *= new Matrix3x3(
            scale.X, 0,       center.X * (1 - scale.X),
            0,       scale.Y, center.Y * (1 - scale.Y),
            0,       0,       1);
    }
    public static void Rotate(ref Matrix3x3 transform, float angle)
    {
        var cos = MathF.Cos(angle);
        var sin = MathF.Sin(angle);
        transform *= new Matrix3x3(
            cos, -sin, 0,
            sin, cos,  0,
            0,   0,    1);
    }
    public static void Rotate(ref Matrix3x3 transform, float angle, Vector2 center)
    {
        var cos = MathF.Cos(angle);
        var sin = MathF.Sin(angle);
        transform *= new Matrix3x3(
            cos, -sin, center.X * (1 - cos) + center.Y * sin,
            sin, cos,  center.Y * (1 - cos) - center.X * sin,
            0,   0,    1);
    }
    
    public static Matrix4x4 Expand(Matrix3x3 mtx)
    {
        return new Matrix4x4(
            mtx.M11, mtx.M12, 0, mtx.M13,
            mtx.M21, mtx.M22, 0, mtx.M23,
            0,       0,       1, 0, 
            mtx.M31, mtx.M32, 0, mtx.M33
        );
    }
    public override string ToString()
    {
	    return $"|{M11:f4}, {M12:f4}, {M13:f4}|\n" +
	           $"|{M21:f4}, {M22:f4}, {M23:f4}|\n" +
	           $"|{M31:f4}, {M32:f4}, {M33:f4}|";
    }
    public static implicit operator ReadOnlySpan<float>(Matrix3x3 mtx) => new[]
    {
	    mtx.M11, mtx.M12, mtx.M13,
	    mtx.M21, mtx.M22, mtx.M23,
	    mtx.M31, mtx.M32, mtx.M33
    };
    
    public float Determinant => 
	    M11 * (M22 * M33 - M23 * M32)
	    - M12 * (M21 * M33 - M23 * M31)
	    + M13 * (M21 * M32 - M22 * M31);
    public Matrix3x3 Inverted()
    {
	    var a11 = new Matrix2x2(
		    M22, M23,
		    M32, M33
	    ).Determinant;
	    var a12 = -new Matrix2x2(
		    M21, M23,
		    M31, M33
	    ).Determinant;
	    var a13 = new Matrix2x2(
		    M21, M22,
		    M31, M32
	    ).Determinant;
	    var det = a11 + a12 + a13;
	    
	    a11 /= det;
	    a12 /= det;
	    a13 /= det;
	    
	    var a21 = -new Matrix2x2(
		    M12, M13,
		    M32, M33
	    ).Determinant / det;
	    var a22 = new Matrix2x2(
		    M11, M13,
		    M31, M33
	    ).Determinant / det;
	    var a23 = -new Matrix2x2(
		    M11, M12,
		    M31, M32
	    ).Determinant / det;
	    
	    var a31 = new Matrix2x2(
		    M12, M13,
		    M22, M23
	    ).Determinant / det;
	    var a32 = -new Matrix2x2(
		    M11, M13,
		    M21, M23
	    ).Determinant / det;
	    var a33 = new Matrix2x2(
		    M11, M12,
		    M21, M22
	    ).Determinant / det;
	    return new Matrix3x3(
		    a11, a21, a31,
		    a12, a22, a32,
		    a13, a23, a33
	    );
    }
    public static Matrix3x3 Extract(Matrix4x4 mtx) =>
	    new(
		    mtx.M11, mtx.M12, mtx.M14,
		    mtx.M21, mtx.M22, mtx.M24,
		    mtx.M41, mtx.M42, mtx.M44
	    );
}