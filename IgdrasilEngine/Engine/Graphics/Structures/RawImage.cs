using IgdrasilEngine.Editor.Attributes;
using Silk.NET.OpenGL;
using StbImageSharp;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public struct RawImage
{
    [SerializableField] public uint Width { get; }
    [SerializableField] public uint Height { get; }
    [SerializableField] public byte[] Data { get; }

    [SerializableField] public List<Parameter> Parameters { get; }

    public RawImage() { }

    public RawImage(uint width, uint height, byte[] data)
    {
        Parameters = new List<Parameter>();
        Width = width;
        Height = height;
        Data = data;
    }

    public RawImage(Stream stream)
    {
        var image = ImageResult.FromStream(stream);
        if (image == null)
            throw new IOException("Failed to load image!");
        Parameters = new List<Parameter>();
        Width = (uint)image.Width;
        Height = (uint)image.Height;
        Data = image.Data;
    }
    
    [Serializable]
    public class Parameter
    {
        [SerializableField] public TextureParameterName Name { get; }
        [SerializableField] public int Value;

        public Parameter(TextureParameterName name, int value)
        {
            Name = name;
            Value = value;
        }
    }
}
