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

    public void Load(IRenderContext context)
    {
        var shader = context.CreateShader(_shaders);
        context.GetShaderBuffer()[_name] = shader;
    }

    public void Unload(IRenderContext context)
    {
        var buffer = context.GetShaderBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
    }
}