using IgdrasilEngine.Engine.Attributes;
using Silk.NET.OpenGL;
using StbImageSharp;
using StbImageWriteSharp;
using ColorComponents = StbImageWriteSharp.ColorComponents;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public struct RawImage
{
    [SerializableField] public uint Width { get; private set; }
    [SerializableField] public uint Height { get; private set;  }
    [SerializableField] public byte[] Data { get; private set;  }

    [SerializableField] public List<Parameter> Parameters { get; private set; }

    public RawImage() { }

    public RawImage(uint width, uint height, byte[] data)
    {
        Parameters = [];
        Width = width;
        Height = height;
        Data = data;
    }
    public RawImage(uint width, uint height)
    {
        Parameters = [];
        Width = width;
        Height = height;
        Data = new byte[width * height * 4];
    }

    public RawImage(Stream stream)
    {
        var image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha);
        if (image == null)
            throw new IOException("Failed to load image!");
        Parameters = [];
        Width = (uint)image.Width;
        Height = (uint)image.Height;
        Data = image.Data;
    }

    public void SaveBmp(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteBmp(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    public void SavePng(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WritePng(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    public void SaveJpg(Stream stream, int quality)
    {
        var writer = new ImageWriter();
        writer.WriteJpg(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream, quality);
    }
    public void SaveHdr(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteHdr(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    public void SaveTga(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteTga(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    
    public int ColorBits => (int)(Data.Length / (Width * Height));
    
    [Serializable]
    public class Parameter
    {
        [SerializableField] public TextureParameterName Name { get; private set; }
        [SerializableField] public int Value { get; private set; }

        public Parameter(TextureParameterName name, int value)
        {
            Name = name;
            Value = value;
        }
    }
}
