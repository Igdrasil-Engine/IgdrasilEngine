using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[Serializable]
public struct Matrix2x4
{
	[SerializableField, ShowInInspector] public readonly float M11;
	[SerializableField, ShowInInspector] public readonly float M12;
	[SerializableField, ShowInInspector] public readonly float M21;
	[SerializableField, ShowInInspector] public readonly float M22;
	[SerializableField, ShowInInspector] public readonly float M31;
	[SerializableField, ShowInInspector] public readonly float M32;
	[SerializableField, ShowInInspector] public readonly float M41;
	[SerializableField, ShowInInspector] public readonly float M42;

	public Matrix2x4(
		float m11, float m12, 
		float m21, float m22, 
		float m31, float m32, 
		float m41, float m42) {
		M11 = m11;
		M12 = m12;
		M21 = m21;
		M22 = m22;
		M31 = m31;
		M32 = m32;
		M41 = m41;
		M42 = m42;
	}

	public Matrix2x4(float value) : this(
		value, value,
		value, value,
		value, value,
		value, value)
	{}
	public Matrix2x4(Matrix2x4 original) : this(
		original.M11, original.M12,
		original.M21, original.M22,
		original.M31, original.M32,
		original.M41, original.M42)
	{}

	public Matrix4x2 Transpose => new (
		M11, M21, M31, M41, 
		M12, M22, M32, M42
	);

	public static Matrix2x4 operator +(Matrix2x4 a, Matrix2x4 b)
	{
		return new Matrix2x4(
			a.M11 + b.M11, a.M12 + b.M12, 
			a.M21 + b.M21, a.M22 + b.M22, 
			a.M31 + b.M31, a.M32 + b.M32, 
			a.M41 + b.M41, a.M42 + b.M42
		);
	}

	public static Matrix2x4 operator -(Matrix2x4 a, Matrix2x4 b)
	{
		return new Matrix2x4(
			a.M11 - b.M11, a.M12 - b.M12, 
			a.M21 - b.M21, a.M22 - b.M22, 
			a.M31 - b.M31, a.M32 - b.M32, 
			a.M41 - b.M41, a.M42 - b.M42
		);
	}
	
	public static Vector4 operator *(Matrix2x4 a, Vector2 b)
	{
		return new Vector4(
			a.M11 * b.X + a.M12 * b.Y,
			a.M21 * b.X + a.M22 * b.Y,
			a.M31 * b.X + a.M32 * b.Y,
			a.M41 * b.X + a.M42 * b.Y
		);
	}
	public static Matrix2x4 operator *(Matrix2x4 a, Matrix2x2 b)
	{
		return new Matrix2x4(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M31 * b.M11 + a.M32 * b.M21,
			a.M31 * b.M12 + a.M32 * b.M22,
			a.M41 * b.M11 + a.M42 * b.M21,
			a.M41 * b.M12 + a.M42 * b.M22
		);
	}

	public static Matrix3x4 operator *(Matrix2x4 a, Matrix3x2 b)
	{
		return new Matrix3x4(
			a.M11 * b.M11 + a.M12 * b.M21,
			a.M11 * b.M12 + a.M12 * b.M22,
			a.M11 * b.M13 + a.M12 * b.M23,
			a.M21 * b.M11 + a.M22 * b.M21,
			a.M21 * b.M12 + a.M22 * b.M22,
			a.M21 * b.M13 + a.M22 * b.M23,
			a.M31 * b.M11 + a.M32 * b.M21,
			a.M31 * b.M12 + a.M32 * b.M22,
			a.M31 * b.M13 + a.M32 * b.M23,
			a.M41 * b.M11 + a.M42 * b.M21,
			a.M41 * b.M12 + a.M42 * b.M22,
			a.M41 * b.M13 + a.M42 * b.M23
		);
	}

	public static Matrix4x4 operator *(Matrix2x4 a, Matrix4x2 b)
	{
		return new Matrix4x4(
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
			a.M31 * b.M14 + a.M32 * b.M24,
			a.M41 * b.M11 + a.M42 * b.M21,
			a.M41 * b.M12 + a.M42 * b.M22,
			a.M41 * b.M13 + a.M42 * b.M23,
			a.M41 * b.M14 + a.M42 * b.M24
		);
	}
	public override string ToString()
	{
		return $"|{M11:f4}, {M12:f4}|\n" +
		       $"|{M21:f4}, {M22:f4}|\n" +
		       $"|{M31:f4}, {M32:f4}|\n" +
		       $"|{M41:f4}, {M42:f4}|";
	}
	public static implicit operator ReadOnlySpan<float>(Matrix2x4 mtx) => new[]
	{
		mtx.M11, mtx.M12,
		mtx.M21, mtx.M22,
		mtx.M31, mtx.M32,
		mtx.M41, mtx.M42
	};
}