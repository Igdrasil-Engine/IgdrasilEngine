using System.Reflection;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.IO;

public class PackedAssembly(string filepath)
{
    [SerializableField("Data")] private readonly byte[] _data = Encode(File.ReadAllBytes(filepath));


    public void Load() => Assembly.Load(Decode(_data));

    private static byte[] Encode(byte[] data)
    {
        return data;
    }
    private static byte[] Decode(byte[] data)
    {
        return data;
    }
}