using System.Xml.Serialization;

namespace IgdrasilEngine.Engine.IO;

public static class XmlUtils
{
    public static string Serialize(object value)
    {
        var serializer = new XmlSerializer(value.GetType());
        using var stream = new MemoryStream();
        serializer.Serialize(stream, value);
        stream.Position = 0;

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
    public static object? Deserialize(string value, Type type)
    {
        var serializer = new XmlSerializer(type);
        using var stream = new MemoryStream();
        using(var writer = new StreamWriter(stream))
            writer.Write(value);
        stream.Position = 0;
        return serializer.Deserialize(stream);
    }
}