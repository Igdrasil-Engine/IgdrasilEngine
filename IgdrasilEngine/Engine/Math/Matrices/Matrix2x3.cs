using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Matrices;

[Serializable]
public struct Matrix2x3
{
	[SerializableField] public readonly float M11;
	[SerializableField] public readonly float M12;
	[SerializableField] public readonly float M21;
	[SerializableField] public readonly float M22;
	[SerializableField] public readonly float M31;
	[SerializableField] public readonly float M32;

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

	public Matrix2x3(float value) {
		M11 = value;
		M12 = value;
		M21 = value;
		M22 = value;
		M31 = value;
		M32 = value;
	}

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
}