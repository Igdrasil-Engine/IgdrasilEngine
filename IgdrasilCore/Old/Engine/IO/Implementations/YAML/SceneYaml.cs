using System.Collections;
using System.Globalization;
using System.Reflection;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Mathematics;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.Implementations.YAML;

public class SceneYaml : IFileFormat<Scene>
{
    public void Save(string file, Scene data)
    { 
        var yamlNodes = new Dictionary<YamlNode, YamlNode>();
        var guids = new Dictionary<object, Guid>();

        var guid = SerializeCollection(data, yamlNodes, guids);
        yamlNodes.Add("Root", guid);
        
        var yaml = new YamlStream(new YamlDocument(new YamlMappingNode(yamlNodes)));
        using var writer = File.CreateText(file);
        yaml.Save(writer, false);
    }

    private static string SerializeCollection(
        Collection collection, 
        IDictionary<YamlNode, YamlNode> yaml, 
        IDictionary<object, Guid> guids)
    {
        if (guids.TryGetValue(collection, out var guid)) return guid.ToString();

        guid = collection.GUID;
        guids.Add(collection, guid);
        var collections = new YamlSequenceNode(collection.Collections.Select(pair =>
            SerializeCollection(pair.Value, yaml, guids)).Select(dummy => new YamlScalarNode(dummy)));
        var entities = new YamlSequenceNode(collection.Entities.Select(entity =>
            SerializeEntity(entity, yaml, guids)).Select(dummy => new YamlScalarNode(dummy)));
        var systems = new YamlSequenceNode(collection.Systems.Select(system =>
            SerializeSystem(system, yaml, guids)).Select(dummy => new YamlScalarNode(dummy)));
        
        yaml.Add(guid.ToString(), new YamlMappingNode(
            new KeyValuePair<YamlNode, YamlNode>("Type", "Collection"),
            new KeyValuePair<YamlNode, YamlNode>("EPS", 
                collection.ExecuteParentSystems.ToString(CultureInfo.InvariantCulture)),
            new KeyValuePair<YamlNode, YamlNode>("Entities", entities),
            new KeyValuePair<YamlNode, YamlNode>("Systems", systems),
            new KeyValuePair<YamlNode, YamlNode>("Collections", collections)
        ));
        return guid.ToString();
    }

    private static string SerializeEntity(
        Entity entity, 
        IDictionary<YamlNode, YamlNode> yaml,
        IDictionary<object, Guid> guids)
    {
        if (guids.TryGetValue(entity, out var guid)) return guid.ToString();
        
        guid = entity.GUID;
        guids.Add(entity, guid);
        var componentNodes = new HashSet<YamlNode>();
        var enumerator = entity.GetComponents();
        while (enumerator.MoveNext()) 
            foreach (var node in enumerator.Current
                         .Select(component => SerializeComponent(component, yaml, guids))
                         .Select(dummy => new YamlScalarNode(dummy)))
                componentNodes.Add(node);
        var components = new YamlSequenceNode(componentNodes);
        
        var tagNodes = new Dictionary<YamlNode, YamlNode>();
        var tags = entity.GetTags();
        while (tags.MoveNext())
            tagNodes.Add(tags.Current, SerializeComponent(entity.GetComponentByTag(tags.Current), yaml, guids));
        var taggedComponents = new YamlMappingNode(tagNodes);
        

        yaml.Add(guid.ToString(), new YamlMappingNode(
            new KeyValuePair<YamlNode, YamlNode>("Type", "Entity"),
            new KeyValuePair<YamlNode, YamlNode>("IsActive", 
                entity.IsActive.ToString(CultureInfo.InvariantCulture)),
            new KeyValuePair<YamlNode, YamlNode>("Components", components),
            new KeyValuePair<YamlNode, YamlNode>("TaggedComponents", taggedComponents)
        ));
        return guid.ToString();
    }

    private static string SerializeComponent(
        Component component, 
        IDictionary<YamlNode, YamlNode> yaml,
        IDictionary<object, Guid> guids)
    {
        if (guids.TryGetValue(component, out var guid)) return guid.ToString();
        guid = component.GUID;
        guids.Add(component, guid);
        
        yaml.Add(guid.ToString(), new YamlMappingNode(
            new KeyValuePair<YamlNode, YamlNode>("Type", "Component"),
            new KeyValuePair<YamlNode, YamlNode>("Name", component.GetType().AssemblyQualifiedName!),
            new KeyValuePair<YamlNode, YamlNode>("Fields", SerializeFields(component, yaml, guids))
        ));

        return guid.ToString();
    }

    private static string SerializeSystem(
        ECS.System system, 
        IDictionary<YamlNode, YamlNode> yaml,
        IDictionary<object, Guid> guids)
    {
        if (guids.TryGetValue(system, out var guid)) return guid.ToString();
        guid = system.GUID;
        guids.Add(system, guid);
        
        yaml.Add(guid.ToString(), new YamlMappingNode(
            new KeyValuePair<YamlNode, YamlNode>("Type", "System"),
            new KeyValuePair<YamlNode, YamlNode>("Name", system.GetType().AssemblyQualifiedName!),
            new KeyValuePair<YamlNode, YamlNode>("IsActive", 
                system.IsActive.ToString(CultureInfo.InvariantCulture)),
            new KeyValuePair<YamlNode, YamlNode>("IsParallelStart", 
                system.IsParallelStart.ToString(CultureInfo.InvariantCulture)),
            new KeyValuePair<YamlNode, YamlNode>("IsParallelUpdate", 
                system.IsParallelUpdate.ToString(CultureInfo.InvariantCulture)),
            new KeyValuePair<YamlNode, YamlNode>("IsParallelEnd", 
                system.IsParallelEnd.ToString(CultureInfo.InvariantCulture)),
            new KeyValuePair<YamlNode, YamlNode>("Fields", SerializeFields(system, yaml, guids))
        ));

        return guid.ToString();
    }

    private const BindingFlags Flag = BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.Instance;
    private static YamlMappingNode SerializeFields(
        object obj,
        IDictionary<YamlNode, YamlNode> yaml,
        IDictionary<object, Guid> guids)
    {
        var nodes = (from field in obj.GetType().GetFields(Flag)
            where Attribute.IsDefined(field, typeof(SerializableField)) 
            select new KeyValuePair<YamlNode, YamlNode>(field.Name, 
                SerializeField(field.GetValue(obj), yaml, guids))).ToList();
        nodes.AddRange(from field in obj.GetType().GetProperties(Flag)
            where Attribute.IsDefined(field, typeof(SerializableField)) 
            select new KeyValuePair<YamlNode, YamlNode>(field.Name, 
                SerializeField(field.GetValue(obj), yaml, guids)));
        return new YamlMappingNode(nodes);
    }

    private static YamlNode SerializeField(
        object? obj,
        IDictionary<YamlNode, YamlNode> yaml,
        IDictionary<object, Guid> guids)
    {
        return obj switch
        {
            byte val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            short val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            int val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            long val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            float val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            double val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            bool val => new YamlScalarNode(val.ToString(CultureInfo.InvariantCulture)),
            string val => new YamlScalarNode(val),
            Vector2 val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Vector2"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture))),
            Vector2i val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Vector2i"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture))),
            Vector3 val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Vector3"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Z", val.Z.ToString(CultureInfo.InvariantCulture))),
            Vector3i val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Vector3i"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Z", val.Z.ToString(CultureInfo.InvariantCulture))),
            Vector4 val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Vector4"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Z", val.Z.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("W", val.W.ToString(CultureInfo.InvariantCulture))),
            Vector4i val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Vector4i"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Z", val.Z.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("W", val.W.ToString(CultureInfo.InvariantCulture))),
            Quaternion val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Quaternion"),
                new KeyValuePair<YamlNode, YamlNode>("X", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Y", val.Y.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("Z", val.Z.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("W", val.W.ToString(CultureInfo.InvariantCulture))),
            Color4<Rgba> val => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", "Color4"),
                new KeyValuePair<YamlNode, YamlNode>("R", val.X.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("G", val.Y.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("B", val.Z.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<YamlNode, YamlNode>("A", val.W.ToString(CultureInfo.InvariantCulture))),
            GameObject gameObject => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", obj.GetType().AssemblyQualifiedName!),
                new KeyValuePair<YamlNode, YamlNode>("GUID", gameObject.GUID.ToString())
            ),
            Enum @enum => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", @enum.GetType().AssemblyQualifiedName!),
                new KeyValuePair<YamlNode, YamlNode>("Value", @enum.ToString())),
            null => new YamlScalarNode(),
            Delegate d => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Target", SerializeField(d.Target, yaml, guids)),
                    new KeyValuePair<YamlNode, YamlNode>("Method", d.Method.Name),
                    new KeyValuePair<YamlNode, YamlNode>("Invocations", SerializeField(d.GetInvocationList().Where(@delegate => @delegate != d), yaml, guids))
            ),
            IEnumerable enumerable => SerializeEnumerable(enumerable, yaml, guids),
            _ => new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Type", obj.GetType().AssemblyQualifiedName!),
                new KeyValuePair<YamlNode, YamlNode>("Fields", SerializeFields(obj, yaml, guids))
            )
        };
    }

    private static YamlNode SerializeEnumerable(
        IEnumerable enumerable,
        IDictionary<YamlNode, YamlNode> yaml,
        IDictionary<object, Guid> guids)
    {
        var dictionary = true;
        
        var os = enumerable.Cast<object>().ToList();
        foreach (var o in os.Where(o => !o.GetType().Name.StartsWith("KeyValuePair")))
            dictionary = false;

        if (dictionary)
        {
            return new YamlMappingNode(from o in os let type = o.GetType() 
                let key = type.GetProperty("Key")?.GetValue(o) 
                let value = type.GetProperty("Value")?.GetValue(o) 
                select new KeyValuePair<YamlNode, YamlNode>(
                    key.ToString(), 
                    SerializeField(value, yaml, guids)
                ));
        }
        return new YamlSequenceNode(os.Select(o => SerializeField(o, yaml, guids)));
    }

    public Scene Load(string file)
    {
        // TODO: Do scene loading
        throw new NotImplementedException();
    }
}