using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace IgdrasilEngine.Engine.IO;

public static class YamlUtils
{
    private static readonly ISerializer Serializer = new SerializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .EnablePrivateConstructors()
        .Build();
    
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .EnablePrivateConstructors()
        .Build();
    public static string Serialize(object value)
    {
        return Serializer.Serialize(value);
    }
    public static object? Deserialize(string value, Type type)
    {
        return Deserializer.Deserialize(value, type);
    }
    public static T Deserialize<T>(string value)
    {
        return Deserializer.Deserialize<T>(value);
    }
}