using System.Text;
using Newtonsoft.Json;

namespace IgdrasilEngine.Engine.IO;

public static class JsonUtils
{
    public static string Serialize(object? value, bool prettyPrint = false) =>
        JsonConvert.SerializeObject(value, Formatting.None, new JsonSerializerSettings
        {
            Formatting = prettyPrint ? Formatting.Indented : Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        });
    public static byte[] SerializeToBytes(object? value, bool prettyPrint = false) => 
        Encoding.UTF8.GetBytes(Serialize(value, prettyPrint));
    public static object? Deserialize(string value, Type type) =>
        JsonConvert.DeserializeObject(value, type, new JsonSerializerSettings
        {
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
            NullValueHandling = NullValueHandling.Ignore
        });
    public static object? DeserializeFromBytes(byte[] value, Type type) => 
        Deserialize(Encoding.UTF8.GetString(value), type);

    public static T? Deserialize<T>(string value) =>
        JsonConvert.DeserializeObject<T>(value, new JsonSerializerSettings
        {
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
            NullValueHandling = NullValueHandling.Ignore
        });
    public static T? DeserializeFromBytes<T>(byte[] value) => 
        Deserialize<T>(Encoding.UTF8.GetString(value));
}