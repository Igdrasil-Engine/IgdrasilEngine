using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

public class TextureLoadingTask : IGraphicsLoadingTask
{
    private readonly string _name;
    private readonly RawImage _image;

    public TextureLoadingTask(string name, RawImage image)
    {
        _name = name;
        _image = image;
    }

    public void Load(IRenderContext context)
    {
        var shader = context.CreateTexture(_image);
        context.GetTextureBuffer()[_name] = shader;
    }

    public void Unload(IRenderContext context)
    {
        var buffer = context.GetTextureBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
    }
}