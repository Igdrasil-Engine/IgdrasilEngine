using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Matrices;

[Serializable]
public struct Matrix2x2
{
	[SerializableField] public readonly float M11;
	[SerializableField] public readonly float M12;
	[SerializableField] public readonly float M21;
	[SerializableField] public readonly float M22;

	public Matrix2x2(
		float m11, float m12, 
		float m21, float m22) {
		M11 = m11;
		M12 = m12;
		M21 = m21;
		M22 = m22;
	}

	public Matrix2x2(float value) {
		M11 = value;
		M12 = value;
		M21 = value;
		M22 = value;
	}

	public Matrix2x2 Transpose => new (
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

	public static Matrix2x2 operator -(Matrix2x2 a, Matrix2x2 b)
	{
		return new Matrix2x2(
			a.M11 - b.M11, a.M12 - b.M12, 
			a.M21 - b.M21, a.M22 - b.M22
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
}