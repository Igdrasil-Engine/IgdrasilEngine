using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public struct GLTexture : ITexture
{
    public uint Width { get; }
    public uint Height { get; }
    private readonly GL _gl;
    private readonly uint _id;

    internal GLTexture(GL gl, RawImage image)
    {
        _gl = gl;
        _id = gl.GenTexture();
        Width = image.Width;
        Height = image.Height;
        gl.BindTexture(TextureTarget.Texture2D, _id);
        
        gl.TexImage2D<byte>(TextureTarget.Texture2D, 0, 
            InternalFormat.Rgba, image.Width, image.Height, 
            0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        
        foreach (var parameter in image.Parameters)
            gl.TexParameter(TextureTarget.Texture2D, parameter.Name, parameter.Value);

        gl.GenerateMipmap(TextureTarget.Texture2D);
    }

    public void Bind()
    {
        _gl.BindTexture(TextureTarget.Texture2D, _id);
    }

    public void Unbind()
    {
        _gl.BindTexture(TextureTarget.Texture2D, 0);
    }

    public void Dispose()
    {
        _gl.DeleteTexture(_id);
    }

    uint IPointable<uint>.GetPointer() => _id;
}