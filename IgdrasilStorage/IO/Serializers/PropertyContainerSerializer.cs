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
                var block = container[guid];
                writer.Write(guid);
                writer.Write(".length=");
                writer.WriteLine(block.References.Count);
                foreach (var (key, value) in block.References)
                {
                    switch (value)
                    {
                        case LinkReference reference:
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("Link");
                            
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.GUID.ToString());
                            break;
                        case NullReference:
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("Null");
                            break;
                        case RealNumberReference reference:
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("RealNumber");
                            
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value);
                            break;
                        case SignedNumberReference reference:
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("SignedNumber");
                            
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value);
                            break;
                        case StringReference reference:
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("String");
                            
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value);
                            break;
                        case UnsignedNumberReference reference:
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".type=");
                            writer.WriteLine("UnsignedNumber");
                            
                            writer.Write(guid);
                            writer.Write(".references.");
                            writer.Write(key);
                            writer.Write(".value=");
                            writer.WriteLine(reference.Value);
                            break;
                        default:
                            throw new NotImplementedException("Reference not implemented!");
                    }
                }
            }

            writer.Flush();
        }
        return stream.ToArray();
    }

    public UniversalObjectContainer? Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using (var reader = new StreamReader(stream))
        {
            
        }

        return null;
    }
}