using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
/// <summary>
/// Скомпилированная программа шейдера
/// </summary>
public struct CompiledShaderProgram
{
    /// <summary>
    /// Формат скомпилированного шейдера
    /// </summary>
    [SerializableField] public int Format { get; private set; }
    /// <summary>
    /// Бинарные данные скомпилированного шейдера
    /// </summary>
    [SerializableField] public byte[] Binary { get; private set; }

    /// <summary>
    /// Инициализирует скомпилированную программу шейдера из потока
    /// </summary>
    /// <param name="stream">Поток для чтения данных</param>
    public CompiledShaderProgram(Stream stream)
    {
        using var reader = new BinaryReader(stream);
        Format = reader.ReadInt32();
        var len = reader.ReadInt32();
        Binary = reader.ReadBytes(len);
    }
    /// <summary>
    /// Инициализирует скомпилированную программу шейдера из бинарных данных
    /// </summary>
    /// <param name="binary">Бинарные данные скомпилированного шейдера</param>
    /// <param name="format">Формат скомпилированного шейдера</param>
    public CompiledShaderProgram(byte[] binary, int format)
    {
        Binary = binary;
        Format = format;
    }
    /// <summary>
    /// Сохраняет скомпилированную программу шейдера в поток
    /// </summary>
    /// <param name="stream">Поток для записи данных</param>
    public void Save(Stream stream)
    {
        using var writer = new BinaryWriter(stream);
        writer.Write(Convert.ToInt32(Format));
        writer.Write(Binary.Length);
        writer.Write(Binary);
    }
}