using System.Collections;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SapphireCodegen;

public static class YamlConfig
{
    public static Dictionary<string, object> LoadFromFile(string path)
    {
        var yaml = File.ReadAllText(path);
        return FromYamlString(yaml);
    }

    public static Dictionary<string, object> FromYamlString(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance) // опционально
            .Build();

        var obj = deserializer.Deserialize<object>(yaml);
        return ConvertNode(obj) as Dictionary<string, object> ?? new Dictionary<string, object>();
    }

    private static object ConvertNode(object node)
    {
        switch (node)
        {
            case IDictionary<object, object> dictObj:
            {
                var dict = new Dictionary<string, object>();
                foreach (var kv in dictObj)
                {
                    var key = kv.Key?.ToString() ?? string.Empty;
                    dict[key] = ConvertNode(kv.Value);
                }
                return dict;
            }
            case IDictionary<string, object> dictStr:
            {
                var dict = new Dictionary<string, object>();
                foreach (var kv in dictStr)
                    dict[kv.Key] = ConvertNode(kv.Value);
                return dict;
            }
            case IEnumerable list and not string:
                return list.OfType<object>().Select(ConvertNode).ToList();
            default:
                return node;
        }
    }
}