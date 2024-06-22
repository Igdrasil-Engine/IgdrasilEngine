using System.Text.Json;

namespace IgdrasilStorage.IO;

public static class JsonUtils
{
    public static string Serialize(object value)
    {
        using var stream = new MemoryStream();
        JsonSerializer.Serialize(stream, value);

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
    public static object? Deserialize(string value, Type type)
    {
        using var stream = new MemoryStream();
        using(var writer = new StreamWriter(stream))
            writer.Write(value);
        
        return JsonSerializer.Deserialize(stream, type);
    }
    public static T? Deserialize<T>(string value)
    {
        using var stream = new MemoryStream();
        using(var writer = new StreamWriter(stream))
            writer.Write(value);
        
        return JsonSerializer.Deserialize<T>(stream);
    }
}