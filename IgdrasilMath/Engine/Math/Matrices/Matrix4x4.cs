using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Matrices;

[Serializable]
public struct Matrix4x4
{
	[SerializableField, ShowInInspector] public readonly float M11;
	[SerializableField, ShowInInspector] public readonly float M12;
	[SerializableField, ShowInInspector] public readonly float M13;
	[SerializableField, ShowInInspector] public readonly float M14;
	[SerializableField, ShowInInspector] public readonly float M21;
	[SerializableField, ShowInInspector] public readonly float M22;
	[SerializableField, ShowInInspector] public readonly float M23;
	[SerializableField, ShowInInspector] public readonly float M24;
	[SerializableField, ShowInInspector] public readonly float M31;
	[SerializableField, ShowInInspector] public readonly float M32;
	[SerializableField, ShowInInspector] public readonly float M33;
	[SerializableField, ShowInInspector] public readonly float M34;
	[SerializableField, ShowInInspector] public readonly float M41;
	[SerializableField, ShowInInspector] public readonly float M42;
	[SerializableField, ShowInInspector] public readonly float M43;
	[SerializableField, ShowInInspector] public readonly float M44;

	public Matrix4x4(
		float m11, float m12, float m13, float m14, 
		float m21, float m22, float m23, float m24, 
		float m31, float m32, float m33, float m34, 
		float m41, float m42, float m43, float m44) {
		M11 = m11;
		M12 = m12;
		M13 = m13;
		M14 = m14;
		M21 = m21;
		M22 = m22;
		M23 = m23;
		M24 = m24;
		M31 = m31;
		M32 = m32;
		M33 = m33;
		M34 = m34;
		M41 = m41;
		M42 = m42;
		M43 = m43;
		M44 = m44;
	}

	public Matrix4x4(float value) : this(
		value, value, value, value,
		value, value, value, value,
		value, value, value, value,
		value, value, value, value)
	{}
	public Matrix4x4(Matrix4x4 original) : this(
		original.M11, original.M12, original.M13, original.M14,
		original.M21, original.M22, original.M23, original.M24,
		original.M31, original.M32, original.M33, original.M34,
		original.M41, original.M42, original.M43, original.M44)
	{}
	public Matrix4x4 Transpose => new (
		M11, M21, M31, M41, 
		M12, M22, M32, M42, 
		M13, M23, M33, M43, 
		M14, M24, M34, M44
	);


	public static Matrix4x4 Identity => new(
		1, 0, 0, 0,
		0, 1, 0, 0,
		0, 0, 1, 0,
		0, 0, 0, 1
	);
	public static Matrix4x4 operator +(Matrix4x4 a, Matrix4x4 b)
	{
		return new Matrix4x4(
			a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13, a.M14 + b.M14, 
			a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23, a.M24 + b.M24, 
			a.M31 + b.M31, a.M32 + b.M32, a.M33 + b.M33, a.M34 + b.M34, 
			a.M41 + b.M41, a.M42 + b.M42, a.M43 + b.M43, a.M44 + b.M44
		);
	}

	public static Matrix4x4 operator -(Matrix4x4 a, Matrix4x4 b)
	{
		return new Matrix4x4(
			a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13, a.M14 - b.M14, 
			a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23, a.M24 - b.M24, 
			a.M31 - b.M31, a.M32 - b.M32, a.M33 - b.M33, a.M34 - b.M34, 
			a.M41 - b.M41, a.M42 - b.M42, a.M43 - b.M43, a.M44 - b.M44
		);
	}
	public static Vector4 operator *(Matrix4x4 a, Vector4 b)
	{
		return new Vector4(
			a.M11 * b.X + a.M12 * b.Y + a.M13 * b.Z + a.M14 * b.W,
			a.M21 * b.X + a.M22 * b.Y + a.M23 * b.Z + a.M24 * b.W,
			a.M31 * b.X + a.M32 * b.Y + a.M33 * b.Z + a.M34 * b.W,
			a.M41 * b.X + a.M42 * b.Y + a.M43 * b.Z + a.M44 * b.W
		);
	}
	public static Matrix2x4 operator *(Matrix4x4 a, Matrix2x4 b)
	{
		return new Matrix2x4(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
			a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
			a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
			a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
			a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42
		);
	}

	public static Matrix3x4 operator *(Matrix4x4 a, Matrix3x4 b)
	{
		return new Matrix3x4(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
			a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
			a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
			a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
			a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
			a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
			a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43
		);
	}

	public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
	{
		return new Matrix4x4(
			a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
			a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
			a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
			a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,
			a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
			a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
			a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
			a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,
			a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
			a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
			a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
			a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,
			a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
			a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
			a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
			a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44
		);
	}



	public static void Translate(ref Matrix4x4 transform, Vector3 shift)
	{
		transform *= new Matrix4x4(
			1, 0, 0, shift.X,
			0, 1, 0, shift.Y,
			0, 0, 1, shift.Z,
			0, 0, 0, 1
		);
	}

	public static void Scale(ref Matrix4x4 transform, float scale)
	{
		transform *= new Matrix4x4(
			scale, 0, 0, 0,
			0, scale, 0, 0,
			0, 0, scale, 0,
			0, 0, 0, 1
		);
	}

	public static void Scale(ref Matrix4x4 transform, float scale, Vector3 center)
    {
	    transform *= new Matrix4x4(
		    scale, 0, 0, center.X * (1 - scale),
		    0, scale, 0, center.Y * (1 - scale),
		    0, 0, scale, center.Z * (1 - scale),
		    0, 0, 0, 1
	    );
    }
    public static void Scale(ref Matrix4x4 transform, Vector3 scale)
    {
	    transform *= new Matrix4x4(
		    scale.X, 0, 0, 0,
		    0, scale.Y, 0, 0,
		    0, 0, scale.Z, 0,
		    0, 0, 0, 1
	    );
    }
    public static void Scale(ref Matrix4x4 transform, Vector3 scale, Vector3 center)
    {
	    transform *= new Matrix4x4(
		    scale.X, 0, 0, center.X * (1 - scale.X),
		    0, scale.Y, 0, center.Y * (1 - scale.Y),
		    0, 0, scale.Z, center.Z * (1 - scale.Z),
		    0, 0, 0, 1
	    );
    }

    public static void RotateZ(ref Matrix4x4 transform, float angle)
    {
	    var cos = MathF.Cos(angle);
	    var sin = MathF.Sin(angle);
	    transform *= new Matrix4x4(
		    cos, -sin, 0, 0,
		    sin, cos, 0, 0,
		    0, 0, 1, 0,
		    0, 0, 0, 1
	    );
    }
    public static void RotateZ(ref Matrix4x4 transform, float angle, Vector3 center)
    {
        var cos = MathF.Cos(angle);
        var sin = MathF.Sin(angle);
        
        transform *= new Matrix4x4(
	        cos, -sin, 0, center.X * (1 - cos) + center.Y * sin,
	        sin, cos, 0, center.Y * (1 - cos) - center.X * sin,
	        0, 0, 1, 0,
	        0, 0, 0, 1
        );
    }

    public static void RotateY(ref Matrix4x4 transform, float angle)
    {
	    var cos = MathF.Cos(angle);
	    var sin = MathF.Sin(angle);
	    transform *= new Matrix4x4(
		    cos, 0, -sin, 0,
		    0, 1, 0, 0,
		    sin, 0, cos, 0,
		    0, 0, 0, 1
	    );
    }
    public static void RotateY(ref Matrix4x4 transform, float angle, Vector3 center)
    {
	    var cos = MathF.Cos(angle);
	    var sin = MathF.Sin(angle);

	    transform *= new Matrix4x4(
		    cos, 0, -sin, center.X * (1 - cos) + center.Z * sin,
		    0, 1, 0, 0,
		    sin, 0, cos, center.Z * (1 - cos) - center.X * sin,
		    0, 0, 0, 1
	    );
    }

    public static void RotateX(ref Matrix4x4 transform, float angle)
    {
	    var cos = MathF.Cos(angle);
	    var sin = MathF.Sin(angle);
	    transform *= new Matrix4x4(
		    1, 0, 0, 0,
		    0, cos, -sin, 0,
		    0, sin, cos, 0,
		    0, 0, 0, 1
	    );
    }
    public static void RotateX(ref Matrix4x4 transform, float angle, Vector3 center)
    {
	    var cos = MathF.Cos(angle);
	    var sin = MathF.Sin(angle);
        
	    transform *= new Matrix4x4(
		    1, 0, 0, 0,
		    0, cos, -sin, center.Y * (1 - cos) + center.Z * sin,
		    0, sin, cos, center.Z * (1 - cos) - center.Y * sin,
		    0, 0, 0, 1
	    );
    }
    
    public static void Rotate(ref Matrix4x4 transform, Quaternion rotation)
    {
	    var x2 = rotation.X * rotation.X;
	    var y2 = rotation.Y * rotation.Y;
	    var z2 = rotation.Z * rotation.Z;
	    var d = rotation.W * rotation.W - x2 - y2 - z2;

	    var rxy = 2 * rotation.X * rotation.Y;
	    var rxz = 2 * rotation.X * rotation.Z;
	    var rxw = 2 * rotation.X * rotation.W;
	    var ryz = 2 * rotation.Y * rotation.Z;
	    var ryw = 2 * rotation.Y * rotation.W;
	    var rzw = 2 * rotation.Z * rotation.W;

	    transform *= new Matrix4x4(
		    d + 2 * x2,	rxy - rzw,	rxz + ryw,	0,
		    rxy + rzw,	d + 2 * y2,	ryz - rxw,	0,
		    rxz - ryw,	ryz + rxw,	d + 2 * z2,	0,
		    0,			0,			0,			1
	    );
    }
    public static void Rotate(ref Matrix4x4 transform, Quaternion rotation, Vector3 center)
    {
	    var x2 = rotation.X * rotation.X;
	    var y2 = rotation.Y * rotation.Y;
	    var z2 = rotation.Z * rotation.Z;
	    var d = rotation.W * rotation.W - x2 - y2 - z2;

	    var rxy = 2 * rotation.X * rotation.Y;
	    var rxz = 2 * rotation.X * rotation.Z;
	    var rxw = 2 * rotation.X * rotation.W;
	    var ryz = 2 * rotation.Y * rotation.Z;
	    var ryw = 2 * rotation.Y * rotation.W;
	    var rzw = 2 * rotation.Z * rotation.W;
	    
	    var m11 = d + 2 * x2;
	    var m12 = rxy - rzw;
	    var m13 = rxz + ryw;
	    
	    var m21 = rxy + rzw;
	    var m22 = d + 2 * y2;
	    var m23 = ryz - rxw;
	    
	    var m31 = rxz - ryw;
	    var m32 = ryz + rxw;
	    var m33 = d + 2 * z2;
	    
	    transform *= new Matrix4x4(
		    m11,	m12,	m13,	center.Z * (1 - m11) - center.Y * m12 - center.Z * m13,
		    m21,	m22,	m23,	center.Y * (1 - m22) - center.X * m21 - center.Z * m23,
		    m31,	m32,	m33,	center.Z * (1 - m33) - center.X * m31 - center.Y * m32,
		    0,		0,		0,		1
	    );
    }
    public override string ToString()
    {
	    return $"|{M11:f4}, {M12:f4}, {M13:f4}, {M14:f4}|\n" +
	           $"|{M21:f4}, {M22:f4}, {M23:f4}, {M24:f4}|\n" +
	           $"|{M31:f4}, {M32:f4}, {M33:f4}, {M34:f4}|\n" +
	           $"|{M41:f4}, {M42:f4}, {M43:f4}, {M44:f4}|";
    }
    public static implicit operator ReadOnlySpan<float>(Matrix4x4 mtx) => new[]
    {
	    mtx.M11, mtx.M12, mtx.M13, mtx.M14,
	    mtx.M21, mtx.M22, mtx.M23, mtx.M24,
	    mtx.M31, mtx.M32, mtx.M33, mtx.M34,
	    mtx.M41, mtx.M42, mtx.M43, mtx.M44
    };

    public float Determinant => 
	    M11 * (M22 * (M33 * M44 - M34 * M43) - M23 * (M32 * M44 - M42 * M34) + M24 * (M32 * M43 - M33 * M42))
	    - M12 * (M21 * (M33 * M44 - M34 * M43) - M23 * (M31 * M44 - M41 * M34) + M24 * (M31 * M43 - M33 * M41))
	    + M13 * (M21 * (M32 * M44 - M34 * M42) - M22 * (M31 * M44 - M41 * M34) + M24 * (M31 * M42 - M32 * M41))
	    - M14 * (M21 * (M32 * M43 - M33 * M42) - M22 * (M31 * M43 - M41 * M33) + M23 * (M31 * M42 - M32 * M41));
    public Matrix4x4 Inverted()
    {
	    var a11 = new Matrix3x3(
		    M22, M23, M24,
		    M32, M33, M34,
		    M42, M43, M44
	    ).Determinant;
	    var a12 = -new Matrix3x3(
		    M21, M23, M24, 
		    M31, M33, M34, 
		    M41, M43, M44
	    ).Determinant;
	    var a13 = new Matrix3x3(
		    M21, M22, M24,
		    M31, M32, M34,
		    M41, M42, M44
	    ).Determinant;
	    var a14 = -new Matrix3x3(
		    M21, M22, M23,
		    M31, M32, M33,
		    M41, M42, M43
	    ).Determinant;
	    var det = M11 * a11 + M12 * a12 + M13 * a13 + M14 * a14;
	    
	    a11 /= det;
	    a12 /= det;
	    a13 /= det;
	    a14 /= det;
	    
	    var a21 = -new Matrix3x3(
		    M12, M13, M14,
		    M32, M33, M34,
		    M42, M43, M44
	    ).Determinant / det;
	    var a22 = new Matrix3x3(
		    M11, M13, M14, 
		    M31, M33, M34, 
		    M41, M43, M44
	    ).Determinant / det;
	    var a23 = -new Matrix3x3(
		    M11, M12, M14,
		    M31, M32, M34,
		    M41, M42, M44
	    ).Determinant / det;
	    var a24 = new Matrix3x3(
		    M11, M12, M13,
		    M31, M32, M33,
		    M41, M42, M43
	    ).Determinant / det;
	    
	    var a31 = new Matrix3x3(
		    M12, M13, M14,
		    M22, M23, M24,
		    M42, M43, M44
	    ).Determinant / det;
	    var a32 = -new Matrix3x3(
		    M11, M13, M14, 
		    M21, M23, M24, 
		    M41, M43, M44
	    ).Determinant / det;
	    var a33 = new Matrix3x3(
		    M11, M12, M14,
		    M21, M22, M24,
		    M41, M42, M44
	    ).Determinant / det;
	    var a34 = -new Matrix3x3(
		    M11, M12, M13,
		    M21, M22, M23,
		    M41, M42, M43
	    ).Determinant / det;
	    
	    var a41 = -new Matrix3x3(
		    M12, M13, M14,
		    M22, M23, M24,
		    M32, M33, M34
	    ).Determinant / det;
	    var a42 = new Matrix3x3(
		    M11, M13, M14, 
		    M21, M23, M24, 
		    M31, M33, M34
	    ).Determinant / det;
	    var a43 = -new Matrix3x3(
		    M11, M12, M14,
		    M21, M22, M24,
		    M31, M32, M34
	    ).Determinant / det;
	    var a44 = new Matrix3x3(
		    M11, M12, M13,
		    M21, M22, M23,
		    M31, M32, M33
	    ).Determinant / det;
	    
	    return new Matrix4x4(
		    a11, a21, a31, a41,
		    a12, a22, a32, a42,
		    a13, a23, a33, a43,
		    a14, a24, a34, a44
	    );
    }

    // public Matrix4x4 AffineInverted()
    // {
	   //  var invM = new Matrix3x3(
		  //   M11, M12, M13,
		  //   M21, M22, M23,
		  //   M31, M32, M33
	   //  ).Inverted();
	   //  var invB = invM * new Vector3(-M14, -M24, -M34);
	   //  return new Matrix4x4(
		  //   invM.M11, invM.M12, invM.M13, invB.X,
		  //   invM.M21, invM.M22, invM.M23, invB.Y,
		  //   invM.M31, invM.M32, invM.M33, invB.Z,
		  //   0, 0, 0, 1
	   //  );
    // }
}