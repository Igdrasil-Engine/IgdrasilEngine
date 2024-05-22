using System.Collections;
using System.Globalization;
using IgdrasilEngine.Engine.IO.Containing;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.Implementations.YAML;

public class ContainerYaml : IFileFormat<Container>
{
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

            var nodeData = new YamlMappingNode { { "Type", content.Type.AssemblyQualifiedName! } };
            if (dataDict.Children.Count > 0) nodeData.Add("Data", dataDict);
            if (linksDict.Children.Count > 0) nodeData.Add("Links", linksDict);
            nodes.Add(content.GUID.ToString(), nodeData);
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
                
                var type = Type.GetType(typeNode.Value);
                if (type == null)
                    throw new IOException("Container YAML parsing error! Type is not found!");
                var content = new Content(type, guid);
                if (contentShell.Children.ContainsKey("Data"))
                {
                    if (contentShell["Data"] is not YamlMappingNode fieldsNode)
                        throw new IOException(
                            $"Container YAML parsing error! Wrong data node {contentShell["Fields"]}!");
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
                                $"Container YAML parsing error! Wrong string node {value} in content {guidStr.Value}!");
                        if (valueStr.Value == null)
                            throw new IOException(
                                $"Container YAML parsing error! String value in content {guidStr.Value} is null!");
                        content.Data.Add(keyStr.Value, valueStr.Value);
                    }
                }
                if (contentShell.Children.ContainsKey("Links"))
                {
                    if (contentShell["Links"] is not YamlMappingNode fieldsNode)
                        throw new IOException(
                            $"Container YAML parsing error! Wrong data node {contentShell["Fields"]}!");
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
                        Guid? val;
                        if (valueStr.Value == null) val = null;
                        else
                        {
                            if (!Guid.TryParse(valueStr.Value, out var g))
                                throw new IOException(
                                    $"Container YAML parsing error! GUID value in content {guidStr.Value} wrong format!");
                            val = g;
                        }

                        content.Links.Add(keyStr.Value, val);
                    }
                }

                var from = Activator.CreateInstance(content.Type);
                
                switch (from)
                {
                    case null:
                        throw new IOException($"Container YAML parsing error! Object instance in content {guidStr.Value} construction error!");
                    case ISerialiable serialiable:
                        container.Link(content, serialiable.Deserialize(content, container));
                        container.AddContent(content);
                        break;
                    case IEnumerable enumerable:
                        switch (enumerable)
                        {
                            case IDictionary dictionary:
                                foreach (var (key, value) in content.Links)
                                {
                                    dictionary.Add(
                                        Guid.TryParse(key, out var keyGuid)
                                            ? container.GetObjectByGUID(keyGuid)
                                            : key,
                                        value.HasValue
                                            ? container.GetObjectByGUID(value.Value)
                                            : null
                                    );
                                }
                                if (content.Data.Count == 0) break; 
                                if (dictionary.GetType().IsGenericType)
                                {
                                    var valueType = dictionary.GetType().GenericTypeArguments[1];
                                    foreach (var (key, value) in content.Data)
                                    {
                                        dictionary.Add(
                                            Guid.TryParse(key, out var keyGuid)
                                                ? container.GetObjectByGUID(keyGuid)
                                                : key,
                                            Convert.ChangeType(value, valueType)
                                        );
                                    }
                                }
                                else 
                                    throw new InvalidCastException("Unpredictable dictionary type!");
                                break;
                            default:
                                // TODO: List and array deserialization
                                break;
                        }
                        break;
                    default:
                        container.Link(content, from);
                        foreach (var (name, value) in content.Links)
                        {
                            var field = content.Type.GetField(name, Container.Flag);
                            if (field != null)
                            {
                                field.SetValue(from, value.HasValue ? container.GetObjectByGUID(value.Value) : null);
                                continue;
                            }

                            var property = content.Type.GetProperty(name, Container.Flag);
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
                            var field = content.Type.GetField(name, Container.Flag);
                            if (field != null)
                            {
                                field.SetValue(from, Convert.ChangeType(value, field.FieldType, CultureInfo.InvariantCulture));
                                continue;
                            }

                            var property = content.Type.GetProperty(name, Container.Flag);
                            if (property != null)
                            {
                                property.SetValue(from, Convert.ChangeType(value, property.PropertyType, CultureInfo.InvariantCulture));
                                continue;
                            }

                            throw new IOException(
                                $"Container YAML parsing error! Object field or property in content {guidStr.Value} not found!");
                        }
                        container.AddContent(content);
                        break;
                }
            }
        }

        return container;
    }
}