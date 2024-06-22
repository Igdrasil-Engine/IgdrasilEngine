using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.IO.Container.References;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.Serializers;

public class PropertyContainerSerializer : IContainerSerializer
{

    public PropertyContainerSerializer() {}

    public byte[] Serialize(UniversalObjectContainer container)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream))
        {
            foreach (var guid in container.GUIDs)
            {
                foreach (var (key, value) in container[guid].References)
                {
                    switch (value)
                    {
                        case LinkReference reference:
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("Link");
                            
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.GUID.ToString());
                            break;
                        case NullReference:
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("Null");
                            break;
                        case RealNumberReference reference:
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("RealNumber");
                            
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                            break;
                        case SignedNumberReference reference:
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("SignedNumber");
                            
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                            break;
                        case StringReference reference:
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("String");
                            
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value);
                            break;
                        case UnsignedNumberReference reference:
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("UnsignedNumber");
                            
                            writer.Write(guid);
                            writer.Write(".");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                            break;
                        default:
                            throw new NotImplementedException("Reference not implemented!");
                    }
                }
            }

            writer.Flush();
            writer.Close();
        }
        return stream.ToArray();
    }

    public UniversalObjectContainer Deserialize(byte[] data)
    {
        var containerTree = new PropertyTree();
        using var stream = new MemoryStream(data);
        using (var reader = new StreamReader(stream))
        {
            do {
                var line = reader.ReadLine();
                if (line == null) break;
                var strings = line.Split('=');
                if (strings.Length != 2)
                    throw new IOException("Property parsing error!");
                containerTree.Add(strings[0], strings[1]);
            } while (true);
        }

        var container = new UniversalObjectContainer();
        foreach (var key in containerTree.Keys)
        {
            var block = new ContainerDataBlock(Guid.Parse(key));
            var blockTree = containerTree[key];
            foreach (var reference in blockTree.Keys)
            {
                var referenceTree = blockTree[reference];
                
                block.References.Add(reference, referenceTree["type"].Value switch
                {
                    "Link" => new LinkReference(Guid.Parse(referenceTree["value"].Value!)),
                    "Null" => new NullReference(),
                    "RealNumber" => new RealNumberReference(double.Parse(
                        referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
                    "SignedNumber" => new SignedNumberReference(long.Parse(
                        referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
                    "String" => new StringReference(referenceTree["value"].Value!),
                    "UnsignedNumber" => new UnsignedNumberReference(ulong.Parse(
                        referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
                    _ =>  throw new NotImplementedException("Reference not implemented!")
                });
            }
            container.Add(block);
        }

        return container;
    }
    
    private class PropertyTree
    {
        public string? Value { get; private set; }
        private readonly Dictionary<string, PropertyTree> _branches = new();
        public PropertyTree this[string str] => _branches[str];
        public IEnumerable<string> Keys => _branches.Keys;

        public void Add(string path, string value)
        {
            var pos = path.IndexOf('.');
            if (pos < 0)
            {
                if (!_branches.ContainsKey(path))
                    _branches.Add(path, new PropertyTree());
                _branches[path].Value = value;
            }
            else
            {
                var key = path[..pos];
                if (!_branches.ContainsKey(key))
                    _branches.Add(key, new PropertyTree());
                _branches[key].Add(path[(pos + 1)..], value);
            }
        }
        public void Remove(string path)
        {
            var pos = path.IndexOf('.');
            if (pos < 0)
            {
                _branches[path].Value = null;
                if (_branches[path].Value == null && _branches[path]._branches.Count == 0)
                    _branches.Remove(path);
            }
            else
            {
                var key = path[..pos];
                _branches[key].Remove(path[(pos + 1)..]);
                if (_branches[key].Value == null && _branches[key]._branches.Count == 0)
                    _branches.Remove(key);
            }
        }
    }
}