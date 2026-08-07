using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>
/// Информация об uniform переменной в шейдере.
/// </summary>
public record UniformInfo(string Name, GraphicsType Type, int Size)
{
    /// <summary>
    /// Получить C# тип, соответствующий OpenGL типу.
    /// </summary>
    public Type GetCSharpType() => Type switch
    {
        GraphicsType.Int => typeof(int),
        GraphicsType.UnsignedInt => typeof(uint),
        GraphicsType.Float => typeof(float),
        GraphicsType.Double => typeof(double),
        
        GraphicsType.DoubleVector2 => typeof(DVector2),
        GraphicsType.FloatVector2 => typeof(FVector2),
        GraphicsType.IntVector2 => typeof(IVector2),
        
        GraphicsType.DoubleVector3 => typeof(DVector3),
        GraphicsType.FloatVector3 => typeof(FVector3),
        GraphicsType.IntVector3 => typeof(IVector3),
        
        GraphicsType.DoubleVector4 => typeof(DVector4),
        GraphicsType.FloatVector4 => typeof(FVector4),
        GraphicsType.IntVector4 => typeof(IVector4),
        
        GraphicsType.FloatMatrix2X2 => typeof(FMatrix2x2),
        GraphicsType.FloatMatrix2X3 => typeof(FMatrix2x3),
        GraphicsType.FloatMatrix2X4 => typeof(FMatrix2x4),
        
        GraphicsType.FloatMatrix3X2 => typeof(FMatrix3x2),
        GraphicsType.FloatMatrix3X3 => typeof(FMatrix3x3),
        GraphicsType.FloatMatrix3X4 => typeof(FMatrix3x4),
        
        GraphicsType.FloatMatrix4X2 => typeof(FMatrix4x2),
        GraphicsType.FloatMatrix4X3 => typeof(FMatrix4x3),
        GraphicsType.FloatMatrix4X4 => typeof(FMatrix4x4),
        
        GraphicsType.Sampler2D => typeof(string), // Текстура передаётся как имя
        _ => typeof(object)
    };
    
    /// <summary>
    /// Проверить, является ли это матрицей.
    /// </summary>
    public bool IsMatrix => Type is >= GraphicsType.FloatMatrix2X2 and <= GraphicsType.FloatMatrix4X4;
    
    /// <summary>
    /// Проверить, является ли это семплером (текстурой).
    /// </summary>
    public bool IsSampler => Type is GraphicsType.Sampler2D or GraphicsType.SamplerCube or GraphicsType.Sampler3D;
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