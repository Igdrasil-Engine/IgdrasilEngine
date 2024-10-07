using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

public class RawShaderLoadingTask : GraphicsLoadingTask
{
    private readonly string _name;
    private readonly CompiledShaderProgram _shaders;

    public RawShaderLoadingTask(string name, CompiledShaderProgram shaderProgram)
    {
        _name = name;
        _shaders = shaderProgram;
    }

    protected override void OnLoad()
    {
        var shader = IgdrasilEngine.Context.CreateShader(_shaders);
        IgdrasilEngine.Context.GetShaderBuffer()[_name] = shader;
    }

    protected override void OnUnload()
    {
        var buffer = IgdrasilEngine.Context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
    }
}