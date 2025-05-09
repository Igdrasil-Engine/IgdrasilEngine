using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[StructLayout(LayoutKind.Sequential)]
public struct Matrix2x3
{
	[SerializableField, ShowInInspector] public float M11;
	[SerializableField, ShowInInspector] public float M12;
	[SerializableField, ShowInInspector] public float M21;
	[SerializableField, ShowInInspector] public float M22;
	[SerializableField, ShowInInspector] public float M31;
	[SerializableField, ShowInInspector] public float M32;

	public Matrix2x3(
		float m11, float m12, 
		float m21, float m22, 
		float m31, float m32) {
		M11 = m11;
		M12 = m12;
		M21 = m21;
		M22 = m22;
		M31 = m31;
		M32 = m32;
	}

	public Matrix2x3(float value) : this(
		value, value,
		value, value,
		value, value)
	{}
	public Matrix2x3(Matrix2x3 original) : this(
		original.M11, original.M12,
		original.M21, original.M22,
		original.M31, original.M32)
	{}

	public Matrix3x2 Transpose => new (
		M11, M21, M31, 
		M12, M22, M32
	);

	public static Matrix2x3 operator +(Matrix2x3 a, Matrix2x3 b)
	{
		return new Matrix2x3(
			a.M11 + b.M11, a.M12 + b.M12, 
			a.M21 + b.M21, a.M22 + b.M22, 
			a.M31 + b.M31, a.M32 + b.M32
		);
	}

	public static Matrix2x3 operator -(Matrix2x3 a, Matrix2x3 b)
	{
		return new Matrix2x3(
			a.M11 - b.M11, a.M12 - b.M12, 
			a.M21 - b.M21, a.M22 - b.M22, 
			a.M31 - b.M31, a.M32 - b.M32
		);
	}
	
	public static Vector3 operator *(Matrix2x3 a, Vector2 b)
	{
		return new Vector3(
			a.M11 * b.X + a.M12 * b.Y,
			a.M21 * b.X + a.M22 * b.Y,
			a.M31 * b.X + a.M32 * b.Y
		);
	}
	public static Matrix2x3 operator *(Matrix2x3 a, Matrix2x2 b)
	{
		return new Matrix2x3(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M31 * b.M11 + a.M32 * b.M21,
			a.M31 * b.M12 + a.M32 * b.M22
		);
	}

	public static Matrix3x3 operator *(Matrix2x3 a, Matrix3x2 b)
	{
		return new Matrix3x3(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M11 * b.M13 + a.M12 * b.M23,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M21 * b.M13 + a.M22 * b.M23,
			a.M31 * b.M11 + a.M32 * b.M21,
			a.M31 * b.M12 + a.M32 * b.M22,
			a.M31 * b.M13 + a.M32 * b.M23
		);
	}

	public static Matrix4x3 operator *(Matrix2x3 a, Matrix4x2 b)
	{
		return new Matrix4x3(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M11 * b.M13 + a.M12 * b.M23,
			a.M11 * b.M14 + a.M12 * b.M24,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M21 * b.M13 + a.M22 * b.M23,
			a.M21 * b.M14 + a.M22 * b.M24,
			a.M31 * b.M11 + a.M32 * b.M21,
			a.M31 * b.M12 + a.M32 * b.M22,
			a.M31 * b.M13 + a.M32 * b.M23,
			a.M31 * b.M14 + a.M32 * b.M24
		);
	}
	public override string ToString()
	{
		return $"|{M11:f4}, {M12:f4}|\n" +
		       $"|{M21:f4}, {M22:f4}|\n" +
		       $"|{M31:f4}, {M32:f4}|";
	}
	public static implicit operator ReadOnlySpan<float>(Matrix2x3 mtx) => new[]
	{
		mtx.M11, mtx.M12,
		mtx.M21, mtx.M22,
		mtx.M31, mtx.M32
	};
}