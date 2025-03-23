using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[Serializable]
public struct Matrix4x2
{
	[SerializableField, ShowInInspector] public readonly float M11;
	[SerializableField, ShowInInspector] public readonly float M12;
	[SerializableField, ShowInInspector] public readonly float M13;
	[SerializableField, ShowInInspector] public readonly float M14;
	[SerializableField, ShowInInspector] public readonly float M21;
	[SerializableField, ShowInInspector] public readonly float M22;
	[SerializableField, ShowInInspector] public readonly float M23;
	[SerializableField, ShowInInspector] public readonly float M24;

	public Matrix4x2(
		float m11, float m12, float m13, float m14, 
		float m21, float m22, float m23, float m24) {
		M11 = m11;
		M12 = m12;
		M13 = m13;
		M14 = m14;
		M21 = m21;
		M22 = m22;
		M23 = m23;
		M24 = m24;
	}

	public Matrix4x2(float value) : this(
		value, value, value, value,
		value, value, value, value)
	{}
	public Matrix4x2(Matrix4x2 original) : this(
		original.M11, original.M12, original.M13, original.M14,
		original.M21, original.M22, original.M23, original.M24)
	{}

	public Matrix2x4 Transpose => new (
		M11, M21, 
		M12, M22, 
		M13, M23, 
		M14, M24
	);

	public static Matrix4x2 operator +(Matrix4x2 a, Matrix4x2 b)
	{
		return new Matrix4x2(
			a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13, a.M14 + b.M14, 
			a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23, a.M24 + b.M24
		);
	}

	public static Matrix4x2 operator -(Matrix4x2 a, Matrix4x2 b)
	{
		return new Matrix4x2(
			a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13, a.M14 - b.M14, 
			a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23, a.M24 - b.M24
		);
	}
	public static Vector2 operator *(Matrix4x2 a, Vector4 b)
	{
		return new Vector2(
			a.M11 * b.X + a.M12 * b.Y + a.M13 * b.Z + a.M14 * b.W,
			a.M21 * b.X + a.M22 * b.Y + a.M23 * b.Z + a.M24 * b.W
		);
	}
	public static Matrix2x2 operator *(Matrix4x2 a, Matrix2x4 b)
	{
		return new Matrix2x2(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42
		);
	}

	public static Matrix3x2 operator *(Matrix4x2 a, Matrix3x4 b)
	{
		return new Matrix3x2(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43
		);
	}

	public static Matrix4x2 operator *(Matrix4x2 a, Matrix4x4 b)
	{
		return new Matrix4x2(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
			a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
			a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44
		);
	}
	public override string ToString()
	{
		return $"|{M11:f4}, {M12:f4}, {M13:f4}, {M14:f4}|\n" +
		       $"|{M21:f4}, {M22:f4}, {M23:f4}, {M24:f4}|";
	}
	public static implicit operator ReadOnlySpan<float>(Matrix4x2 mtx) => new[]
	{
		mtx.M11, mtx.M12, mtx.M13, mtx.M14,
		mtx.M21, mtx.M22, mtx.M23, mtx.M24
	};
}