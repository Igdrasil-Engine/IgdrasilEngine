using System.Text;
using System.Xml.Serialization;

namespace IgdrasilEngine.Engine.IO;

public static class XmlUtils
{
    
    public static string Serialize(object value, XmlAttributeOverrides? overrides = null)
    {
        var serializer = new XmlSerializer(value.GetType(), overrides);
        using var stream = new MemoryStream();
        serializer.Serialize(stream, value);
        stream.Position = 0;

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
    public static object? Deserialize(string value, Type type, XmlAttributeOverrides? overrides = null)
    {
        var serializer = new XmlSerializer(type, overrides);
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(value));
        stream.Position = 0;
        return serializer.Deserialize(stream);
    }
    public static T? Deserialize<T>(string value, XmlAttributeOverrides? overrides = null) => 
        (T?) Deserialize(value, typeof(T), overrides);
}