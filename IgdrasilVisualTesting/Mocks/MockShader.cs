using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockShader : IShader
{
    public uint Pointer { get; init; }

    public int ApplyCount { get; private set; }

    public bool IsDisposed { get; private set; }

    public Dictionary<string, object> Uniforms { get; } = [];

    public Dictionary<string, uint> AttributeLocations { get; } = [];

    public Dictionary<string, UniformInfo> UniformInfos { get; } = [];

    public void Apply()
    {
        ApplyCount++;
    }

    public CompiledShaderProgram Export()
    {
        return new CompiledShaderProgram([], 0);
    }

    public uint GetAttributeLocation(string name)
    {
        return AttributeLocations.GetValueOrDefault(name);
    }

    public IReadOnlyDictionary<string, UniformInfo> GetUniformsInfo()
    {
        return UniformInfos;
    }

    public void SetUniform(string name, uint val) => Uniforms[name] = val;

    public void SetUniform(string name, int val) => Uniforms[name] = val;

    public void SetUniform(string name, float val) => Uniforms[name] = val;

    public void SetUniform(string name, double val) => Uniforms[name] = val;

    public void SetUniform(string name, FVector2 vec) => Uniforms[name] = vec;

    public void SetUniform(string name, IVector2 vec) => Uniforms[name] = vec;

    public void SetUniform(string name, FVector3 vec) => Uniforms[name] = vec;

    public void SetUniform(string name, IVector3 vec) => Uniforms[name] = vec;

    public void SetUniform(string name, FVector4 vec) => Uniforms[name] = vec;

    public void SetUniform(string name, IVector4 vec) => Uniforms[name] = vec;

    public void SetUniform(string name, FMatrix2x2 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix2x3 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix2x4 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix3x2 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix3x3 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix3x4 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix4x2 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix4x3 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void SetUniform(string name, FMatrix4x4 mtx, bool transpose) => Uniforms[name] = (mtx, transpose);

    public void Dispose()
    {
        IsDisposed = true;
    }
}
