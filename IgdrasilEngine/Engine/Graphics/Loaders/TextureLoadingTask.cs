using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics.Loaders;

public class TextureLoadingTask : GraphicsLoadingTask
{
    private readonly string _name;
    private readonly RawImage _image;

    public TextureLoadingTask(string name, RawImage image)
    {
        _name = name;
        _image = image;
    }

    protected override void OnLoad()
    {
        var shader = Igdrasil.Context.CreateTexture(_image);
        Igdrasil.Context.GetTextureBuffer()[_name] = shader;
    }

    protected override void OnUnload()
    {
        var buffer = Igdrasil.Context.GetTextureBuffer();
        buffer[_name].Dispose();
        buffer.Remove(_name);
    }
}