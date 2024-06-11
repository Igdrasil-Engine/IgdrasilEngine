using System.Drawing;
using System.IO.Compression;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.Utils;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using StbImageSharp;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public class Texture : GameObject, ISerialiable
{
    private readonly int _handle;
    public readonly int Width;
    public readonly int Height;
    public readonly int MipmapLevel;
    public CompressionLevel CompressionLevel = CompressionLevel.Optimal;
    
    private TextureMinFilter _minFilter;
    [EditInInspector] public TextureMinFilter MinFilter
    {
        get => _minFilter;
        set
        {
            _minFilter = value;
            Bind();
            GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureMinFilter, (int) _minFilter);
        }
    }
    
    private TextureMagFilter _magFilter;
    [EditInInspector] public TextureMagFilter MagFilter
    {
        get => _magFilter;
        set
        {
            _magFilter = value;
            Bind();
            GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureMagFilter, (int) _magFilter);
        }
    }
    
    private TextureWrapMode _wrapHorizontal;
    [EditInInspector] public TextureWrapMode WrapHorizontal
    {
        get => _wrapHorizontal;
        set
        {
            _wrapHorizontal = value;
            Bind();
            GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureWrapS, (int) _wrapHorizontal);
        }
    }
    
    private TextureWrapMode _wrapVertical;
    [EditInInspector] public TextureWrapMode WrapVertical
    {
        get => _wrapVertical;
        set
        {
            _wrapVertical = value;
            Bind();
            GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureWrapT, (int) _wrapVertical);
        }
    }
    
    private TextureWrapMode _wrapDepth;
    [EditInInspector] public TextureWrapMode WrapDepth
    {
        get => _wrapDepth;
        set
        {
            _wrapDepth = value;
            Bind();
            GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureWrapR, (int) _wrapDepth);
        }
    }
    
    private Color4<Rgba> _borderColor;

    [EditInInspector] public Color4<Rgba> BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Bind();
            GL.TexParameterf(TextureTarget.Texture2d, TextureParameterName.TextureWrapR, 
                new []{ _borderColor.X, _borderColor.Y, _borderColor.Z,_borderColor.W });
        }
    }
    
    public Texture(string filepath, int mipmapLevel = 0)
    {
        StbImage.stbi_set_flip_vertically_on_load(1);
        var image = ImageResult.FromStream(File.OpenRead(filepath), ColorComponents.RedGreenBlueAlpha);
        
        Width = image.Width;
        Height = image.Height;
        
        _handle = GL.GenTexture();
        Bind();
        
        GL.TexImage2D(TextureTarget.Texture2d, mipmapLevel, 
            InternalFormat.Rgba, 
            image.Width, image.Height, 0, 
            PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        if (mipmapLevel > 0)
            GL.GenerateMipmap(TextureTarget.Texture2d);
        
        MinFilter = TextureMinFilter.Linear;
        MagFilter = TextureMagFilter.Linear;
    }
    public Texture(int width, int height, byte[] data, int mipmapLevelLevel = 0)
    {
        Width = width;
        Height = height;
        MipmapLevel = mipmapLevelLevel;
        
        _handle = GL.GenTexture();
        Bind();
        
        GL.TexImage2D(TextureTarget.Texture2d, mipmapLevelLevel, 
            InternalFormat.Rgba, 
            width, height, 0, 
            PixelFormat.Rgba, PixelType.UnsignedByte, data);
        if (mipmapLevelLevel > 0)
            GL.GenerateTextureMipmap(_handle);
        MinFilter = TextureMinFilter.Linear;
        MagFilter = TextureMagFilter.Linear;
        WrapHorizontal = TextureWrapMode.ClampToEdge;
        WrapVertical = TextureWrapMode.ClampToEdge;
        WrapDepth = TextureWrapMode.ClampToEdge;
        BorderColor = Color4.Black;
    }
    
    public void Bind()
    {
        GL.BindTexture(TextureTarget.Texture2d, _handle);
    }

    public byte[] GetData()
    {
        Bind();
        var data = new byte[Width * Height * 4];
        GL.GetTextureImage(_handle, 0, PixelFormat.Rgba, PixelType.UnsignedByte, data);
        return data;
    }

    public Content Serialize(Container container)
    {
        var tex = GetData();
        var encoded = Compression.Compress(tex, CompressionLevel);
        var content = new Content(GetType(), GUID);
        content.Data.Add("Width", Width.ToString());
        content.Data.Add("Height", Height.ToString());
        content.Data.Add("MinFilter", ((int)MinFilter).ToString());
        content.Data.Add("MagFilter", ((int)MagFilter).ToString());
        content.Data.Add("WrapHorizontal", ((int)WrapHorizontal).ToString());
        content.Data.Add("WrapVertical", ((int)WrapVertical).ToString());
        content.Data.Add("WrapDepth", ((int)WrapDepth).ToString());
        content.Data.Add("BorderColor", BorderColor.ToArgb().ToString());
        content.Data.Add("CompressionLevel", ((int)CompressionLevel).ToString());
        content.Data.Add("MipmapLevel", MipmapLevel.ToString());
        content.Data.Add("Data", Convert.ToBase64String(encoded));
        return content;
    }

    public object Deserialize(Content data, Container container)
    {
        var widthStr = data.Data["Width"];
        if (!int.TryParse(widthStr, out var width))
            throw new IOException("Texture parsing error! Width value is incorrect!");
            
        var heightStr = data.Data["Height"];
        if (heightStr == null)  
            throw new IOException("Texture parsing error! Height value is null!");
        if (!int.TryParse(heightStr, out var height))
            throw new IOException("Texture parsing error! Height value is incorrect!");
            
        var mipmapStr = data.Data["Mipmap"];
        if (mipmapStr == null)  
            throw new IOException("Texture parsing error! Mipmap value is null!");
        if (!int.TryParse(mipmapStr, out var mipmap))
            throw new IOException("Texture parsing error! Mipmap value is incorrect!");
        
        var encoded = Convert.FromBase64String(data.Data["Data"]);
        var texture = new Texture(width, height, Compression.Decompress(encoded), mipmap)
        {
            GUID = data.GUID
        };


        if (data.Data.TryGetValue("MinFilter", out var minFilterStr))
        {
            if (!int.TryParse(minFilterStr, out var value))
                throw new IOException("Texture parsing error! Min filter value is incorrect!");
            texture.MinFilter = (TextureMinFilter)value;
        }

        if (data.Data.TryGetValue("MagFilter", out var magFilterStr))
        {
            if (!int.TryParse(magFilterStr, out var value))
                throw new IOException("Texture parsing error! Mag filter value is incorrect!");
            texture.MagFilter = (TextureMagFilter)value;
        }

        if (data.Data.TryGetValue("WrapHorizontal", out var wrapHorizontalStr))
        {
            if (!int.TryParse(wrapHorizontalStr, out var value))
                throw new IOException("Texture parsing error! Mag filter value is incorrect!");
            texture.WrapHorizontal = (TextureWrapMode)value;
        }

        if (data.Data.TryGetValue("WrapVertical", out var wrapVerticalStr))
        {
            if (!int.TryParse(wrapVerticalStr, out var value))
                throw new IOException("Texture parsing error! Mag filter value is incorrect!");
            texture.WrapVertical = (TextureWrapMode)value;
        }

        if (data.Data.TryGetValue("WrapDepth", out var wrapDepthStr))
        {
            if (!int.TryParse(wrapDepthStr, out var value))
                throw new IOException("Texture parsing error! Mag filter value is incorrect!");
            texture.WrapDepth = (TextureWrapMode)value;
        }

        if (data.Data.TryGetValue("BorderColor", out var borderColorStr))
        {
            if (!int.TryParse(borderColorStr, out var value))
                throw new IOException("Texture parsing error! Mag filter value is incorrect!");
            var color = Color.FromArgb(value);
            texture.BorderColor = new Color4<Rgba>(color.R, color.G, color.B, color.A);
        }

        if (data.Data.TryGetValue("CompressionLevel", out var compressionLevelStr))
        {
            if (!int.TryParse(compressionLevelStr, out var value))
                throw new IOException("Texture parsing error! Mag filter value is incorrect!");
            texture.CompressionLevel = (CompressionLevel)value;
        }

        return texture;
    }
}