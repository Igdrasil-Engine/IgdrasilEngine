using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public interface IShader : IDisposable, IPointable<uint>
{
    public void Apply();
    public CompiledShaderProgram Export();
    public uint GetAttributeLocation(string name);
    public void SetUniform(string name, uint val);
    public void SetUniform(string name, int val);
    public void SetUniform(string name, float val);
    public void SetUniform(string name, double val);
    public void SetUniform(string name, Vector2 vec);
    public void SetUniform(string name, Vector2I vec);
    public void SetUniform(string name, Vector3 vec);
    public void SetUniform(string name, Vector3I vec);
    public void SetUniform(string name, Vector4 vec);
    public void SetUniform(string name, Vector4I vec);
    public void SetUniform(string name, Matrix2x2 mtx, bool transpose);
    public void SetUniform(string name, Matrix2x3 mtx, bool transpose);
    public void SetUniform(string name, Matrix2x4 mtx, bool transpose);
    public void SetUniform(string name, Matrix3x2 mtx, bool transpose);
    public void SetUniform(string name, Matrix3x3 mtx, bool transpose);
    public void SetUniform(string name, Matrix3x4 mtx, bool transpose);
    public void SetUniform(string name, Matrix4x2 mtx, bool transpose);
    public void SetUniform(string name, Matrix4x3 mtx, bool transpose);
    public void SetUniform(string name, Matrix4x4 mtx, bool transpose);
}