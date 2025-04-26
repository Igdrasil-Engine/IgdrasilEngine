using System.Reflection;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO;

public class PackedAssembly
{
    [SerializableField("Data")] private readonly byte[] _data;

    internal PackedAssembly(byte[] data)
    {
        _data = Encode(data);
    }
    public PackedAssembly(string filepath) : this(File.ReadAllBytes(filepath)) { }


    public void Load() => AppDomain.CurrentDomain.Load(Decode(_data));

    public void Save(BinaryWriter writer)
    {
        writer.Write(_data.Length);
        writer.Write(_data);
    }

    private static byte[] Encode(byte[] data)
    {
        return data;
    }
    private static byte[] Decode(byte[] data)
    {
        return data;
    }
}