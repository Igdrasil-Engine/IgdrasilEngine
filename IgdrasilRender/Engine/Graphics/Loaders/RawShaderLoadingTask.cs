using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

public class RawShaderLoadingTask : GraphicsLoadingTask
{
    private readonly string _name;
    private readonly CompiledShaderProgram _shaders;
    public string Name => _name;

    public RawShaderLoadingTask(string name, CompiledShaderProgram shaderProgram)
    {
        _name = name;
        _shaders = shaderProgram;
    }

    protected override void OnLoad()
    {
        var shader = Igdrasil.Context.CreateShader(_shaders);
        Igdrasil.Context.GetShaderBuffer()[_name] = shader;
        Igdrasil.Logger.Info("Compiled shader {0} loaded!", _name);
    }

    protected override void OnUnload()
    {
        var buffer = Igdrasil.Context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
        Igdrasil.Logger.Info("Compiled shader {0} unloaded!", _name);
    }
    public override string ToString() => $"RawShaderLoadingTask for '{_name}'";
}