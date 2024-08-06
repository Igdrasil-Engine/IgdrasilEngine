using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

public class ShaderLoadingTask : IGraphicsLoadingTask
{
    private readonly string _name;
    private readonly IReadOnlyList<ShaderScript> _shaders;

    public ShaderLoadingTask(string name, IReadOnlyList<ShaderScript> shaders)
    {
        _name = name;
        _shaders = shaders;
    }

    public void Load()
    {
        var shader = IgdrasilEngine.Context.CreateShader(_shaders);
        IgdrasilEngine.Context.GetShaderBuffer()[_name] = shader;
    }

    public void Unload()
    {
        var buffer = IgdrasilEngine.Context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
    }
}