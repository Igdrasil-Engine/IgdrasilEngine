using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

/// <summary>
/// Задача загрузки скомпилированного шейдера
/// </summary>
public class RawShaderLoadingTask : GraphicsLoadingTask
{
    /// <summary>
    /// Имя шейдера
    /// </summary>
    private readonly string _name;
    /// <summary>
    /// Скомпилированная программа шейдера
    /// </summary>
    private readonly CompiledShaderProgram _shaders;
    /// <summary>
    /// Имя шейдера
    /// </summary>
    public string Name => _name;

    /// <summary>
    /// Создает задачу загрузки скомпилированного шейдера
    /// </summary>
    /// <param name="name">Имя шейдера</param>
    /// <param name="shaderProgram">Скомпилированная программа шейдера</param>
    public RawShaderLoadingTask(string name, CompiledShaderProgram shaderProgram)
    {
        _name = name;
        _shaders = shaderProgram;
    }

    /// <summary>
    /// Загружает ресурсы задачи
    /// </summary>
    protected override void OnLoad()
    {
        var shader = Igdrasil.Context.CreateShader(_shaders);
        Igdrasil.Context.GetShaderBuffer()[_name] = shader;
        Igdrasil.Logger.Info("Compiled shader {0} loaded!", _name);
    }

    /// <summary>
    /// Освобождает ресурсы задачи
    /// </summary>
    protected override void OnUnload()
    {
        var buffer = Igdrasil.Context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
        Igdrasil.Logger.Info("Compiled shader {0} unloaded!", _name);
    }
    /// <summary>
    /// Возвращает строковое представление задачи
    /// </summary>
    /// <returns>Строковое представление задачи</returns>
    public override string ToString() => $"RawShaderLoadingTask for '{_name}'";
}