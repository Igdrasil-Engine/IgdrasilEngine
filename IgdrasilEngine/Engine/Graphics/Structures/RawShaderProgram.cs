using IgdrasilEngine.Editor.Attributes;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct RawShaderProgram
{
    [SerializableField] internal int Format { get; private set; }
    [SerializableField] internal byte[] Binary { get; private set; }

    public RawShaderProgram(Stream stream)
    {
        using var reader = new BinaryReader(stream);
        Format = reader.ReadInt32();
        var len = reader.ReadInt32();
        Binary = reader.ReadBytes(len);
    }
    internal RawShaderProgram(byte[] binary, int format)
    {
        Binary = binary;
        Format = format;
    }

    public void Save(Stream stream)
    {
        using var writer = new BinaryWriter(stream);
        writer.Write(Format);
        writer.Write(Binary.Length);
        writer.Write(Binary);
    }
}