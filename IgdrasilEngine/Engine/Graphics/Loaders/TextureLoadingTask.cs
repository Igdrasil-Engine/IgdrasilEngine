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

    public void Load()
    {
        var shader = IgdrasilEngine.Context.CreateTexture(_image);
        IgdrasilEngine.Context.GetTextureBuffer()[_name] = shader;
    }

    public void Unload()
    {
        var buffer = IgdrasilEngine.Context.GetTextureBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
    }
}