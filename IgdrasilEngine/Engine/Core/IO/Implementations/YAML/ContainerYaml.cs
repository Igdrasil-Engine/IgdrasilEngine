using System.Reflection;
using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.IO.Containing;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.Implementations.YAML;

public class ContainerYaml : IFileFormat<Container>
{

    private const BindingFlags Flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    public void Save(string file, Container data)
    {
        var nodes = new YamlMappingNode();

        foreach (var content in data.GetContent())
        {
            var dataDict = new YamlMappingNode();
            foreach (var (key, value) in content.Data)
                    dataDict.Add(key, value);
            
            var linksDict = new YamlMappingNode();
            foreach (var (key, value) in content.Links)
                if (value.HasValue)
                    linksDict.Add(key, value.Value.ToString());

            nodes.Add(content.GUID.ToString(), new YamlMappingNode(
                "Type",
                content.Type.AssemblyQualifiedName!,
                "Data",
                dataDict,
                "Links",
                linksDict
            ));
        }

        var yaml = new YamlStream(new YamlDocument(nodes));
        using var writer = File.CreateText(file);
        yaml.Save(writer, false);
    }

    public Container Load(string file)
    {
        var yaml = new YamlStream();
        using var reader = File.OpenText(file);
        yaml.Load(reader);
        var container = new Container();
        foreach (var document in yaml.Documents)
        {
            if (document.RootNode is not YamlMappingNode root)
            {
                Console.WriteLine("Container YAML parsing warning! Root is not dictionary!");
                continue;
            }

            foreach (var (guidNode, contentNode) in root)
            {
                if (guidNode is not YamlScalarNode guidStr)
                    throw new IOException($"Container YAML parsing error! Wrong guid node {guidNode}!");
                if (guidStr.Value == null)
                    throw new IOException("Container YAML parsing error! GUID value is null!");
                if (!Guid.TryParse(guidStr.Value, out var guid))
                    throw new IOException("Container YAML parsing error! GUID value wrong format!");

                if (contentNode is not YamlMappingNode contentShell)
                    throw new IOException($"Container YAML parsing error! Content {contentNode} is not dictionary!");
                if (contentShell["Type"] is not YamlScalarNode typeNode)
                    throw new IOException($"Container YAML parsing error! Wrong type node {contentShell["Type"]}!");
                if (typeNode.Value == null)
                    throw new IOException("Container YAML parsing error! Type value is null!");
                if (contentShell["Data"] is not YamlMappingNode fieldsNode)
                    throw new IOException($"Container YAML parsing error! Wrong data node {contentShell["Fields"]}!");

                var type = Type.GetType(typeNode.Value);
                if (type == null)
                    throw new IOException("Container YAML parsing error! Type is not found!");
                var content = new Content(type, guid);

                foreach (var (key, value) in fieldsNode)
                {
                    if (key is not YamlScalarNode keyStr)
                        throw new IOException(
                            $"Container YAML parsing error! Wrong field node {key} in content {guidStr.Value}!");
                    if (keyStr.Value == null)
                        throw new IOException(
                            $"Container YAML parsing error! Field value in content {guidStr.Value} is null!");

                    if (value is not YamlScalarNode valueStr)
                        throw new IOException(
                            $"Container YAML parsing error! Wrong guid node {value} in content {guidStr.Value}!");
                    if (valueStr.Value == null)
                        throw new IOException(
                            $"Container YAML parsing error! GUID value in content {guidStr.Value} is null!");
                    if (!Guid.TryParse(valueStr.Value, out var val))
                        throw new IOException(
                            $"Container YAML parsing error! GUID value in content {guidStr.Value} wrong format!");

                    content.Links.Add(keyStr.Value, val);
                }

                var from = Activator.CreateInstance(content.Type);
                switch (from)
                {
                    case null:
                        throw new IOException($"Container YAML parsing error! Object instance in content {guidStr.Value} construction error!");
                    case ISerialiable serialiable:
                        container.AddContent(content, serialiable.Deserialize(content, container));
                        break;
                    default:
                        foreach (var (name, value) in content.Links)
                        {
                            var field = content.Type.GetField(name, Flag);
                            if (field != null)
                            {
                                field.SetValue(from, value.HasValue ? container.GetObjectByGUID(value.Value) : null);
                                continue;
                            }

                            var property = content.Type.GetProperty(name, Flag);
                            if (property != null)
                            {
                                property.SetValue(from, value.HasValue ? container.GetObjectByGUID(value.Value) : null);
                                continue;
                            }

                            throw new IOException(
                                $"Container YAML parsing error! Object field or property in content {guidStr.Value} not found!");
                        }
                        foreach (var (name, value) in content.Data)
                        {
                            var field = content.Type.GetField(name, Flag);
                            if (field != null)
                            {
                                field.SetValue(from, Convert.ChangeType(value, field.GetType()));
                                continue;
                            }

                            var property = content.Type.GetProperty(name, Flag);
                            if (property != null)
                            {
                                property.SetValue(from, Convert.ChangeType(value, property.GetType()));
                                continue;
                            }

                            throw new IOException(
                                $"Container YAML parsing error! Object field or property in content {guidStr.Value} not found!");
                        }

                        container.AddContent(content, from);
                        break;
                }
            }
        }

        return container;
    }
}