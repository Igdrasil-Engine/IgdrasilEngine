using System.Text.Json;
using System.Text.Json.Nodes;
using IgdrasilEngine.Engine.IO.AssetBundle.References;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class AssetBundleJsonSerializer(bool prettyPrint = false) : IAssetBundleSerializer
{
    public bool PrettyPrint = prettyPrint;

    public byte[] Serialize(AssetBundle container)
    {
        var typeNode = new JsonObject();
        foreach (var type in container.Types)
            typeNode.Add(type.Key, 
                type.Value.AssemblyQualifiedName ?? type.Value.FullName ?? type.Value.Name);
        
        var blockNode = new JsonObject();
        foreach (var guid in container.GUIDs)
        {
            var block = container[guid];
            var referencesNode = new JsonObject();
            foreach (var (key, value) in block.References)
                referencesNode.Add(key, SerializeReference(value));
            
            blockNode.Add(guid.ToString(), new JsonObject
            {
                { "Type", block.Type },
                { "References", referencesNode }
            });
        }

        var containerNode = new JsonObject
        {
            { "Types", typeNode },
            { "Blocks", blockNode }
        };
        using var memoryStream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(memoryStream, new JsonWriterOptions { Indented = PrettyPrint, }))
            containerNode.WriteTo(writer);
            
        return memoryStream.ToArray();

    }
    private static JsonNode SerializeReference(IReference reference)
    {
        return reference switch
        {
            LinkReference value => new JsonObject
            {
                {
                    "Type", 
                    "Link"
                },
                {
                    "Value", 
                    value.GUID
                }
            },
            NullReference => new JsonObject
            {
                {
                    "Type", 
                    "Null"
                }
            },
            RealNumberReference value => new JsonObject
            {
                {
                    "Type", 
                    "RealNumber"
                },
                {
                    "Value", 
                    value.Value
                }
            },
            SignedNumberReference value => new JsonObject
            {
                {
                    "Type", 
                    "SignedNumber"
                },
                {
                    "Value", 
                    value.Value
                }
            },
            StringReference value => new JsonObject
            {
                {
                    "Type",
                    "String"
                },
                {
                    "Value", 
                    value.Value
                }
            },
            UnsignedNumberReference value => new JsonObject
            {
                {
                    "Type", 
                    "UnsignedNumber"
                },
                {
                    "Value", 
                    value.Value
                }
            },
            ArrayReference value => SerializeArrayReference(value),
            _ => throw new IndexOutOfRangeException("Reference type is not supported!")
        };
    }

    private static JsonObject SerializeArrayReference(ArrayReference value)
    {
        var json = new JsonArray();
        foreach (var reference in value.References)
            json.Add(SerializeReference(reference));
        
        return new JsonObject
        {
            {
                "Type", 
                "Array"
            },
            {
                "Value", 
                json
            }
        };
    }

    public AssetBundle? Deserialize(byte[] data)
    {
        using (var memoryStream = new MemoryStream(data, false))
        {
            var json = JsonNode.Parse(memoryStream);

            var container = new AssetBundle();

            if (json is not JsonObject node) return null;
            
            if (node["Types"] is not JsonObject types) return null;
            foreach (var (key, type) in types)
            {
                try
                {
                    // Old style format
                    container.Types.Add(key,
                        Type.GetType(System.Text.Encoding.UTF8.GetString(
                            Convert.FromBase64String(
                                type?.GetValue<string>()
                                ?? throw new JsonException("Type not found!"))))
                        ?? throw new JsonException("Type not found!"));
                }
                catch
                {
                    container.Types.Add(key,
                        Type.GetType(
                            type?.GetValue<string>()
                            ?? throw new JsonException("Type not found!"))
                        ?? throw new JsonException("Type not found!"));
                }
            }
            
           
            if (node["Blocks"] is not JsonObject blocks) return null;
            
            foreach (var (guidStr, value) in blocks)
            {
                if (guidStr == null)
                    throw new JsonException("GUID is null!");
                if (!Guid.TryParse(guidStr, out var guid))
                    throw new JsonException("GUID parsing error!");

                if (value is not JsonObject blockYaml)
                    throw new JsonException("References is not mapping!");

                var block = new BundleDataBlock(guid, 
                    blockYaml["Type"]?.GetValue<string>() 
                    ?? throw new JsonException("Type not found!"));

                foreach (var (name, referenceYaml) in blockYaml["References"]?.AsObject() ??
                                                      throw new JsonException("References not found!"))
                {
                    if (name == null)
                        throw new JsonException("Name is null!");
                    if (referenceYaml == null)
                        throw new JsonException("Reference is null!");
                    block.References.Add(name, DeserializeReference(referenceYaml));
                }

                container.Add(block);
            }

            return container;
        }
    }
    private static IReference DeserializeReference(JsonNode referenceNode)
    {
        switch (referenceNode)
        {
            case JsonObject node:
                if (node["Type"] is not JsonValue typeYaml)
                    throw new JsonException("Type is not scalar!");
                return typeYaml.GetValue<string>() switch
                {
                    "Link" => new LinkReference((node["Value"] 
                        as JsonValue)?.GetValue<Guid>() ?? throw new FormatException()),
                    "Null" => new NullReference(),
                    "RealNumber" => new RealNumberReference((node["Value"] 
                        as JsonValue)?.GetValue<double>() ?? throw new FormatException()),
                    "SignedNumber" => new SignedNumberReference((node["Value"] 
                        as JsonValue)?.GetValue<long>() ?? throw new FormatException()),
                    "UnsignedNumber" => new UnsignedNumberReference((node["Value"] 
                        as JsonValue)?.GetValue<ulong>() ?? throw new FormatException()), 
                    "String" => new StringReference((node["Value"] 
                        as JsonValue)?.GetValue<string>() ?? throw new FormatException()),
                    "Array" => DeserializeArrayReference(node["Value"] as JsonArray
                                                         ?? throw new FormatException()),
                    null => throw new IndexOutOfRangeException("Type is null!"),
                    _ =>  throw new IndexOutOfRangeException("Reference type is not supported!")
                };
            default:
                throw new IndexOutOfRangeException("Reference type is not supported!");
        }
    }

    private static ArrayReference DeserializeArrayReference(JsonArray array)
    {
        var reference = new ArrayReference();
        foreach (var node in array)
            reference.References.Add(DeserializeReference(node ?? throw new FormatException()));
        
        return reference;
    }
}