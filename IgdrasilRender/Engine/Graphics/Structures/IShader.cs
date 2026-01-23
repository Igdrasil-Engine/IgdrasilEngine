using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Информация об uniform переменной в шейдере.
/// </summary>
public record UniformInfo(string Name, GLEnum Type, int Size)
{
    /// <summary>
    /// Получить C# тип, соответствующий OpenGL типу.
    /// </summary>
    public Type GetCSharpType() => Type switch
    {
        GLEnum.Int => typeof(int),
        GLEnum.UnsignedInt => typeof(uint),
        GLEnum.Float => typeof(float),
        GLEnum.Double => typeof(double),
        
        GLEnum.DoubleVec2 => typeof(DVector2),
        GLEnum.FloatVec2 => typeof(FVector2),
        GLEnum.IntVec2 => typeof(IVector2),
        GLEnum.DoubleVec3 => typeof(DVector3),
        GLEnum.FloatVec3 => typeof(FVector3),
        GLEnum.IntVec3 => typeof(IVector3),
        GLEnum.DoubleVec4 => typeof(DVector4),
        GLEnum.FloatVec4 => typeof(FVector4),
        GLEnum.IntVec4 => typeof(IVector4),
        
        GLEnum.FloatMat2 => typeof(FMatrix2x2),
        GLEnum.FloatMat2x3 => typeof(FMatrix2x3),
        GLEnum.FloatMat2x4 => typeof(FMatrix2x4),
        GLEnum.FloatMat3x2 => typeof(FMatrix3x2),
        GLEnum.FloatMat3 => typeof(FMatrix3x3),
        GLEnum.FloatMat3x4 => typeof(FMatrix3x4),
        GLEnum.FloatMat4x2 => typeof(FMatrix4x2),
        GLEnum.FloatMat4x3 => typeof(FMatrix4x3),
        GLEnum.FloatMat4 => typeof(FMatrix4x4),
        
        GLEnum.Sampler2D => typeof(string), // Текстура передаётся как имя
        _ => typeof(object)
    };
    
    /// <summary>
    /// Проверить, является ли это матрицей.
    /// </summary>
    public bool IsMatrix => Type is >= GLEnum.FloatMat2 and <= GLEnum.FloatMat4x3;
    
    /// <summary>
    /// Проверить, является ли это семплером (текстурой).
    /// </summary>
    public bool IsSampler => Type is GLEnum.Sampler2D or GLEnum.SamplerCube or GLEnum.Sampler3D;
}

public interface IShader : IDisposable, IPointable<uint>
{
    public void Apply();
    public CompiledShaderProgram Export();
    public uint GetAttributeLocation(string name);
    
    /// <summary>
    /// Получить информацию обо всех активных uniforms в шейдере.
    /// </summary>
    public IReadOnlyDictionary<string, UniformInfo> GetUniformsInfo();
    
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