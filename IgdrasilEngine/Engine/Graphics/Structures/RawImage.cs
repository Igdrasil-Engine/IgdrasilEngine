using IgdrasilEngine.Editor.Attributes;
using StbImageSharp;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public struct RawImage
{
    [SerializableField] public uint Width { get; }
    [SerializableField] public uint Height { get; }
    [SerializableField] public byte[] Data { get; }
    

    public RawImage(uint width, uint height, byte[] data)
    {
        Width = width;
        Height = height;
        Data = data;
    }

    public RawImage(Stream stream)
    {
        var image = ImageResult.FromStream(stream);
        if (image == null)
            throw new IOException("Failed to load image!");
        Width = (uint)image.Width;
        Height = (uint)image.Height;
        Data = image.Data;
    }
}