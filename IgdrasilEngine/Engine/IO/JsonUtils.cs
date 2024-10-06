using Newtonsoft.Json;

namespace IgdrasilEngine.Engine.IO;

public static class JsonUtils
{
    public static bool PrettyPrint = true;
    public static string Serialize(object value)
    {
        var serializer = JsonSerializer.Create(new JsonSerializerSettings
        {
            Formatting = PrettyPrint ? Formatting.Indented : Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        });
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, leaveOpen: true))
            using(var jsonWriter = new JsonTextWriter(writer))
                serializer.Serialize(jsonWriter, value);
        
        stream.Position = 0;

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
    public static object? Deserialize(string value, Type type)
    {
        var serializer = JsonSerializer.Create(new JsonSerializerSettings
        {
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
        });
        using var stream = new MemoryStream();
        using(var writer = new StreamWriter(stream, leaveOpen: true))
            writer.Write(value);
        stream.Position = 0;
        
        using var reader = new StreamReader(stream);
        return serializer.Deserialize(reader, type);
    }
    public static T? Deserialize<T>(string value)
    {
        var serializer = JsonSerializer.Create();
        using var stream = new MemoryStream();
        using(var writer = new StreamWriter(stream, leaveOpen: true))
            writer.Write(value);
        stream.Position = 0;
        
        using var reader = new StreamReader(stream);
        using var jsonReader = new JsonTextReader(reader);
        return serializer.Deserialize<T>(jsonReader);
    }
}