using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures.Shaders;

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

/// <summary>
/// Интерфейс шейдера.
/// </summary>
public interface IShader : IDisposable, IPointable<uint>
{
    /// <summary>
    /// Применить шейдер для рендеринга. 
    /// </summary>
    public void Apply();
    /// <summary>
    /// Экспортировать шейдер в компилированную программу.
    /// </summary>
    /// <returns>Компилированная программа шейдера</returns>
    public CompiledShaderProgram Export();
    /// <summary>
    /// Получить локацию атрибута по имени.
    /// </summary>
    /// <param name="name">Имя атрибута</param>
    /// <returns>Локация атрибута</returns>
    public uint GetAttributeLocation(string name);
    
    /// <summary>
    /// Получить информацию обо всех активных uniforms в шейдере.
    /// </summary>
    public IReadOnlyDictionary<string, UniformInfo> GetUniformsInfo();
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="val">Значение uniform переменной</param>
    public void SetUniform(string name, uint val);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="val">Значение uniform переменной</param>
    public void SetUniform(string name, int val);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="val">Значение uniform переменной</param>
    public void SetUniform(string name, float val);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="val">Значение uniform переменной</param>
    public void SetUniform(string name, double val);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="vec">Значение uniform переменной</param>
    public void SetUniform(string name, FVector2 vec);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="vec">Значение uniform переменной</param>
    public void SetUniform(string name, IVector2 vec);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="vec">Значение uniform переменной</param>
    public void SetUniform(string name, FVector3 vec);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="vec">Значение uniform переменной</param>
    public void SetUniform(string name, IVector3 vec);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="vec">Значение uniform переменной</param>
    public void SetUniform(string name, FVector4 vec);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="vec">Значение uniform переменной</param>
    public void SetUniform(string name, IVector4 vec);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix2x2 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix2x3 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix2x4 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix3x2 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix3x3 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix3x4 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix4x2 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix4x3 mtx, bool transpose);
    /// <summary>
    /// Установить значение uniform переменной по имени.
    /// </summary>
    /// <param name="name">Имя uniform переменной</param>
    /// <param name="mtx">Значение uniform переменной</param>
    /// <param name="transpose">Транспонировать матрицу при установке</param>
    public void SetUniform(string name, FMatrix4x4 mtx, bool transpose);
}