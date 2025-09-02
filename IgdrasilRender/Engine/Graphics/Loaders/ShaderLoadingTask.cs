using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

public class ShaderLoadingTask : GraphicsLoadingTask
{
    private readonly string _name;
    private readonly IReadOnlyList<ShaderScript> _shaders;
    public string Name => _name;

    public ShaderLoadingTask(string name, IReadOnlyList<ShaderScript> shaders)
    {
        _name = name;
        _shaders = shaders;
    }

    protected override void OnLoad()
    {
        var shader = Igdrasil.Context.CreateShader(_shaders);
        Igdrasil.Context.GetShaderBuffer()[_name] = shader;
        Igdrasil.Logger.Info("Shader {0} loaded!", _name);
    }

    protected override void OnUnload()
    {
        var buffer = Igdrasil.Context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
        Igdrasil.Logger.Info("Shader {0} unloaded!", _name);
    }

    public override string ToString() => $"ShaderLoadingTask for '{_name}'";
}