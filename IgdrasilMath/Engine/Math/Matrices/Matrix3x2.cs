using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[StructLayout(LayoutKind.Sequential)]
public struct Matrix3x2
{
	[SerializableField, ShowInInspector] public float M11;
	[SerializableField, ShowInInspector] public float M12;
	[SerializableField, ShowInInspector] public float M13;
	[SerializableField, ShowInInspector] public float M21;
	[SerializableField, ShowInInspector] public float M22;
	[SerializableField, ShowInInspector] public float M23;

	public Matrix3x2(
		float m11, float m12, float m13, 
		float m21, float m22, float m23) {
		M11 = m11;
		M12 = m12;
		M13 = m13;
		M21 = m21;
		M22 = m22;
		M23 = m23;
	}

	public Matrix3x2(float value) : this(
		value, value, value,
		value, value, value)
	{}
	public Matrix3x2(Matrix3x2 original) : this(
		original.M11, original.M12, original.M13,
		original.M21, original.M22, original.M23)
	{}

	public Matrix2x3 Transpose => new (
		M11, M21, 
		M12, M22, 
		M13, M23
	);

	public static Matrix3x2 operator +(Matrix3x2 a, Matrix3x2 b)
	{
		return new Matrix3x2(
			a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13, 
			a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23
		);
	}

	public static Matrix3x2 operator -(Matrix3x2 a, Matrix3x2 b)
	{
		return new Matrix3x2(
			a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13, 
			a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23
		);
	}
	
	public static Vector2 operator *(Matrix3x2 a, Vector3 b)
	{
		return new Vector2(
			a.M11 * b.X + a.M12 * b.Y + a.M13 * b.Z,
			a.M21 * b.X + a.M22 * b.Y + a.M23 * b.Z
		);
	}
	public static Matrix2x2 operator *(Matrix3x2 a, Matrix2x3 b)
	{
		return new Matrix2x2(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32
		);
	}

	public static Matrix3x2 operator *(Matrix3x2 a, Matrix3x3 b)
	{
		return new Matrix3x2(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33
		);
	}

	public static Matrix4x2 operator *(Matrix3x2 a, Matrix4x3 b)
	{
		return new Matrix4x2(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33,
			a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33,
			a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34
		);
	}
	public override string ToString()
	{
		return $"|{M11:f4}, {M12:f4}, {M13:f4}|\n" +
		       $"|{M21:f4}, {M22:f4}, {M23:f4}|";
	}
	public static implicit operator ReadOnlySpan<float>(Matrix3x2 mtx) => new[]
	{
		mtx.M11, mtx.M12, mtx.M13,
		mtx.M21, mtx.M22, mtx.M23
	};
}