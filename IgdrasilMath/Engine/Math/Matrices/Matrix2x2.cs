using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[StructLayout(LayoutKind.Sequential)]
public struct Matrix2x2
{
	[SerializableField, ShowInInspector] public float M11;
	[SerializableField, ShowInInspector] public float M12;
	[SerializableField, ShowInInspector] public float M21;
	[SerializableField, ShowInInspector] public float M22;

	public Matrix2x2(
		float m11, float m12,
		float m21, float m22)
	{
		M11 = m11;
		M12 = m12;
		M21 = m21;
		M22 = m22;
	}

	public Matrix2x2(float value) : this(
		value, value,
		value, value)
	{}
	public Matrix2x2(Matrix2x2 original) : this(
		original.M11, original.M12,
		original.M21, original.M22)
	{}
	public Matrix2x2 Transpose => new(
		M11, M21,
		M12, M22
	);

	public static Matrix2x2 operator +(Matrix2x2 a, Matrix2x2 b)
	{
		return new Matrix2x2(
			a.M11 + b.M11, a.M12 + b.M12,
			a.M21 + b.M21, a.M22 + b.M22
		);
	}
	
	public static Matrix2x2 Identity => new(
		1, 0,
		0, 1
	);
	
	public static Matrix2x2 operator -(Matrix2x2 a, Matrix2x2 b)
	{
		return new Matrix2x2(
			a.M11 - b.M11, a.M12 - b.M12,
			a.M21 - b.M21, a.M22 - b.M22
		);
	}

	public static Vector2 operator *(Matrix2x2 a, Vector2 b)
	{
		return new Vector2(
			a.M11 * b.X + a.M12 * b.Y,
			a.M21 * b.X + a.M22 * b.Y
		);
	}

	public static Matrix2x2 operator *(Matrix2x2 a, Matrix2x2 b)
	{
		return new Matrix2x2(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22
		);
	}

	public static Matrix3x2 operator *(Matrix2x2 a, Matrix3x2 b)
	{
		return new Matrix3x2(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M11 * b.M13 + a.M12 * b.M23,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M21 * b.M13 + a.M22 * b.M23
		);
	}

	public static Matrix4x2 operator *(Matrix2x2 a, Matrix4x2 b)
	{
		return new Matrix4x2(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M11 * b.M13 + a.M12 * b.M23,
			a.M11 * b.M14 + a.M12 * b.M24,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M21 * b.M13 + a.M22 * b.M23,
			a.M21 * b.M14 + a.M22 * b.M24
		);
	}

	public override string ToString()
	{
		return $"|{M11:f4}, {M12:f4}|\n" +
		       $"|{M21:f4}, {M22:f4}|";
	}

	public static implicit operator ReadOnlySpan<float>(Matrix2x2 mtx) => new[]
	{
		mtx.M11, mtx.M12,
		mtx.M21, mtx.M22
	};

	public float Determinant => M11 * M22 - M12 * M21;
	public Matrix2x2 Inverted()
	{
		var det = Determinant;
		return new Matrix2x2(
			M22 / det, -M12 / det,
			-M21 / det, M11 / det
		);
	}
}