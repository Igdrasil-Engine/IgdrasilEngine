namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Интерфейс текстуры
/// </summary>
public interface ITexture : IDisposable, IPointable<uint>
{
    /// <summary>
    /// Ширина текстуры в пикселях
    /// </summary>
    public uint Width { get; }
    /// <summary>
    /// Высота текстуры в пикселях
    /// </summary>
    public uint Height { get; }
    /// <summary>
    /// Привязка текстуры в графический конвейер
    /// </summary>
    public void Bind();
    /// <summary>
    /// Отвязывание текстуры от графического конвейера
    /// </summary>
    public void Unbind();
}