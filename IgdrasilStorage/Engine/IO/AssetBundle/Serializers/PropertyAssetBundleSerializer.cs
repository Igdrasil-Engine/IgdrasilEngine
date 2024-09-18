using System.Globalization;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Container;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

public class PropertyAssetBundleSerializer : IAssetBundleSerializer
{

    public PropertyAssetBundleSerializer() {}

    public byte[] Serialize(AssetBundle container)
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream))
        {
            foreach (var guid in container.GUIDs)
            {
                writer.WriteLine($"{guid}.type={container[guid].Type}");
                foreach (var (key, value) in container[guid].References)
                    SerializeReference($"{guid}.references.{key}", value, writer);
            }

            writer.Flush();
            writer.Close();
        }
        return stream.ToArray();
    }

    private static void SerializeReference(string path, Reference value, StreamWriter writer)
    {
        switch (value)
        {
            case LinkReference reference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("Link");
                            
                writer.Write(path);
                writer.Write(".value=");
                writer.WriteLine(reference.GUID.ToString());
                break;
            case NullReference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("Null");
                break;
            case RealNumberReference reference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("RealNumber");
                            
                writer.Write(path);
                writer.Write(".value=");
                writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                break;
            case SignedNumberReference reference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("SignedNumber");
                            
                writer.Write(path);
                writer.Write(".value=");
                writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                break;
            case StringReference reference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("String");
                            
                writer.Write(path);
                writer.Write(".value=");
                writer.WriteLine(reference.Value);
                break;
            case UnsignedNumberReference reference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("UnsignedNumber");
                            
                writer.Write(path);
                writer.Write(".value=");
                writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                break;
            case ArrayReference reference:
                writer.Write(path);
                writer.Write(".type=");
                writer.WriteLine("Array");
                for (var i = 0; i < reference.References.Count; i++)
                    SerializeReference($"{path}.value.{i}", reference.References[i], writer);
                break;
            default:
                throw new NotImplementedException("Reference not implemented!");
        }
    }

    public AssetBundle Deserialize(byte[] data)
    {
        var containerTree = new PropertiesUtils.PropertyTree();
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

        var container = new AssetBundle();
        foreach (var key in containerTree.Keys)
        {
            var blockTree = containerTree[key];
            var block = new BundleDataBlock(Guid.Parse(key), 
                Type.GetType(blockTree["type"].Value ?? throw new FormatException()) ?? throw new FormatException());
            foreach (var reference in blockTree["references"].Keys)
            {
                var referenceTree = blockTree[reference];
                
                block.References.Add(reference, DeserializeReference(referenceTree));
            }
            container.Add(block);
        }

        return container;
    }

    private static Reference DeserializeReference(PropertiesUtils.PropertyTree referenceTree)
    {
        return referenceTree["type"].Value switch
        {
            "Link" => new LinkReference(Guid.Parse(referenceTree["value"].Value ?? throw new FormatException())),
            "Null" => new NullReference(),
            "RealNumber" => new RealNumberReference(double.Parse(
                referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
            "SignedNumber" => new SignedNumberReference(long.Parse(
                referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
            "String" => new StringReference(referenceTree["value"].Value!),
            "UnsignedNumber" => new UnsignedNumberReference(ulong.Parse(
                referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
            "Array" => DeserializeArrayReference(referenceTree["value"]),
            _ =>  throw new NotImplementedException("Reference not implemented!")
        };
    }

    private static ArrayReference DeserializeArrayReference(PropertiesUtils.PropertyTree tree)
    {
        var reference = new ArrayReference();
        foreach (var key in tree.Keys)
            reference.References.Add(DeserializeReference(tree[key]));
        return reference;
    }
}