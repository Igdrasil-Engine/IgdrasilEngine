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
    public void SetUniform(string name, FVector2 vec);
    public void SetUniform(string name, IVector2 vec);
    public void SetUniform(string name, FVector3 vec);
    public void SetUniform(string name, IVector3 vec);
    public void SetUniform(string name, FVector4 vec);
    public void SetUniform(string name, IVector4 vec);
    public void SetUniform(string name, FMatrix2x2 mtx, bool transpose);
    public void SetUniform(string name, FMatrix2x3 mtx, bool transpose);
    public void SetUniform(string name, FMatrix2x4 mtx, bool transpose);
    public void SetUniform(string name, FMatrix3x2 mtx, bool transpose);
    public void SetUniform(string name, FMatrix3x3 mtx, bool transpose);
    public void SetUniform(string name, FMatrix3x4 mtx, bool transpose);
    public void SetUniform(string name, FMatrix4x2 mtx, bool transpose);
    public void SetUniform(string name, FMatrix4x3 mtx, bool transpose);
    public void SetUniform(string name, FMatrix4x4 mtx, bool transpose);
}