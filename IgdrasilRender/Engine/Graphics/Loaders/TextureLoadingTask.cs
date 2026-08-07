using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;
/// <summary>
/// Задача загрузки текстуры в графический контекст
/// </summary>
public class TextureLoadingTask : GraphicsLoadingTask
{
    /// <summary>
    /// Имя текстуры в графическом контексте
    /// </summary>
    private readonly string _name;
    /// <summary>
    /// Данные текстуры
    /// </summary>
    private readonly RawImage _image;
    /// <summary>
    /// Имя текстуры
    /// </summary>
    public string Name => _name;

    /// <summary>
    /// Создает задачу загрузки текстуры
    /// </summary>
    /// <param name="name">Имя текстуры</param>
    /// <param name="image">Данные текстуры</param>
    public TextureLoadingTask(string name, RawImage image)
    {
        _name = name;
        _image = image;
    }

    /// <summary>
    /// Выполняет загрузку текстуры в графический контекст
    /// </summary>
    protected override void OnLoad()
    {
        var shader = Igdrasil.Context.CreateTexture(_image);
        Igdrasil.Context.GetTextureBuffer()[_name] = shader;
        Igdrasil.Logger.Info("Texture {0} loaded!", _name);
    }
    /// <summary>
    /// Выполняет выгрузку текстуры из графического контекста
    /// </summary>
    protected override void OnUnload()
    {
        var buffer = Igdrasil.Context.GetTextureBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
        Igdrasil.Logger.Info("Texture {0} unloaded!", _name);
    }
    /// <summary>
    /// Возвращает строковое представление задачи
    /// </summary>
    /// <returns>Строковое представление задачи</returns>
    public override string ToString() => $"TextureLoadingTask for '{_name}'";
}