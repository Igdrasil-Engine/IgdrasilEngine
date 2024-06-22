using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.IO.Container.References;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.Serializers;

public class JsonContainerSerializer : IContainerSerializer
{
    public bool PrettyPrint;

    public JsonContainerSerializer(bool prettyPrint = false)
    {
        PrettyPrint = prettyPrint;
    }

    public byte[] Serialize(UniversalObjectContainer container)
    {
        var containerNode = new JsonObject();
        foreach (var guid in container.GUIDs)
        {
            var block = container[guid];
            var referencesNode = new JsonObject();
            foreach (var (key, value) in block.References)
                referencesNode.Add(key, SerializeReference(value));
            
            containerNode.Add(guid.ToString(), referencesNode);
        }

        using var memoryStream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(memoryStream, new JsonWriterOptions { Indented = PrettyPrint, }))
            containerNode.WriteTo(writer);
            
        return memoryStream.ToArray();

    }
    private static JsonNode SerializeReference(Reference reference)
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
            _ => throw new NotImplementedException("Reference not implemented!")
        };
    }

    public UniversalObjectContainer? Deserialize(byte[] data)
    {
        using (var memoryStream = new MemoryStream(data, false))
        {
            var json = JsonNode.Parse(memoryStream);
            
            var container = new UniversalObjectContainer();

            if (json is not JsonObject node) return null;
            foreach (var (guidStr, value) in node)
            {
                if (guidStr == null)
                    throw new JsonException("GUID is null!");
                if (!Guid.TryParse(guidStr, out var guid))
                    throw new JsonException("GUID parsing error!");

                if (value is not JsonObject referencesYaml)
                    throw new JsonException("References is not mapping!");
                var block = new ContainerDataBlock(guid);
                foreach (var (name, referenceYaml) in referencesYaml)
                {
                    if (name == null)
                        throw new JsonException("Name is null!");
                    if (referenceYaml == null)
                        throw new JsonException("Reference is null!");
                    block.References.Add(name, ReferenceDeserialize(referenceYaml));
                }

                container.Add(block);
            }
            return container;
        }
    }
    private static Reference ReferenceDeserialize(JsonNode referenceNode)
    {
        switch (referenceNode)
        {
            case JsonObject node:
                if (node["Type"] is not JsonValue typeYaml)
                    throw new NotImplementedException("Type is not scalar!");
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
                    null => throw new NotImplementedException("Type is null!"),
                    _ => throw new NotImplementedException("Reference not implemented!")
                };
            default:
                throw new NotImplementedException("Reference not implemented!");
        }
    }
}