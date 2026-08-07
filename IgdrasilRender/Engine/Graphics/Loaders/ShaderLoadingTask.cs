using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;

namespace IgdrasilEngine.Engine.Graphics.Loaders;
/// <summary>
/// Задача загрузки шейдера
/// </summary>
public class ShaderLoadingTask : GraphicsLoadingTask
{
    /// <summary>
    /// Имя шейдера
    /// </summary>
    private readonly string _name;
    /// <summary>
    /// Шейдерные скрипты
    /// </summary>
    private readonly IReadOnlyList<ShaderScript> _shaders;
    /// <summary>
    /// Имя шейдера
    /// </summary>
    public string Name => _name;
    /// <summary>
    /// Создает задачу загрузки шейдера
    /// </summary>
    /// <param name="name">Имя шейдера</param>
    /// <param name="shaders">Шейдерные скрипты</param>
    public ShaderLoadingTask(string name, IReadOnlyList<ShaderScript> shaders)
    {
        _name = name;
        _shaders = shaders;
    }
    /// <summary>
    /// Загружает ресурсы задачи
    /// </summary>
    protected override void OnLoad()
    {
        var shader = Igdrasil.Context.CreateShader(_shaders);
        Igdrasil.Context.GetShaderBuffer()[_name] = shader;
        Igdrasil.Logger.Info("Shader {0} loaded!", _name);
    }
    /// <summary>
    /// Освобождает ресурсы задачи
    /// </summary>
    protected override void OnUnload()
    {
        var buffer = Igdrasil.Context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
        Igdrasil.Logger.Info("Shader {0} unloaded!", _name);
    }
    /// <summary>
    /// Возвращает строковое представление задачи
    /// </summary>
    /// <returns>Строковое представление задачи</returns>
    public override string ToString() => $"ShaderLoadingTask for '{_name}'";
}