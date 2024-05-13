using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using StbImageSharp;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public class Texture
{
    public readonly int Handle;
    public readonly int Width;
    public readonly int Height;

    public void SetTextureMinFilter(TextureMinFilter filter)
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int) filter);
    }
    
    public void SetTextureMagFilter(TextureMagFilter filter)
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int) filter);
    }
    
    public void SetTextureWrapHorizontal(TextureWrapMode mode)
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int) mode);
    }
    
    public void SetTextureWrapVertical(TextureWrapMode mode)
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int) mode);
    }
    
    public void SetTextureWrapDepth(TextureWrapMode mode)
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapR, (int) mode);
    }
    
    public void SetTextureBorderColor(Color4 color)
    {
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapR, 
            new []{ color.R, color.G, color.B,color.A });
    }
    
    
    public Texture(string filepath, int mipmapLevel = 0)
    {
        Handle = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        
        StbImage.stbi_set_flip_vertically_on_load(1);
        var image = ImageResult.FromStream(File.OpenRead(filepath), ColorComponents.RedGreenBlueAlpha);

        Width = image.Width;
        Height = image.Height;
        
        GL.TexImage2D(TextureTarget.Texture2D, mipmapLevel, 
            PixelInternalFormat.Rgba, 
            image.Width, image.Height, 0, 
            PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        if (mipmapLevel > 0)
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
        
        SetTextureMinFilter(TextureMinFilter.Linear);
        SetTextureMagFilter(TextureMagFilter.Linear);
    }
}