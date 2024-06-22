using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.IO.Container.References;

namespace IgdrasilEngine.Engine.IO.Serializers;

public class BinaryContainerSerializer : IContainerSerializer
{
    public virtual byte[] Serialize(UniversalObjectContainer container)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream))
        {
            writer.Write(container.Length);
            foreach (var guid in container.GUIDs)
            {
                var block = container[guid];
                writer.Write(block.GUID.ToString());
                writer.Write(block.References.Count);
                foreach (var (key, value) in block.References)
                {
                    writer.Write(key);
                    switch (value)
                    {
                        case LinkReference reference:
                            writer.Write(1);
                            writer.Write(reference.GUID.ToString());
                            break;
                        case NullReference:
                            writer.Write(2);
                            break;
                        case RealNumberReference reference:
                            writer.Write(3);
                            writer.Write(reference.Value);
                            break;
                        case SignedNumberReference reference:
                            writer.Write(4);
                            writer.Write(reference.Value);
                            break;
                        case StringReference reference:
                            writer.Write(5);
                            writer.Write(reference.Value);
                            break;
                        case UnsignedNumberReference reference:
                            writer.Write(6);
                            writer.Write(reference.Value);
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

    public virtual UniversalObjectContainer? Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        var container = new UniversalObjectContainer();
        var blockCount = reader.ReadInt32();
        for (var i = 0; i < blockCount; i++)
        {
            var block = new ContainerDataBlock(Guid.Parse(reader.ReadString()));
            var refCount = reader.ReadInt32();
            for (var j = 0; j < refCount; j++)
            {
                var key = reader.ReadString();
                var refType = reader.ReadInt32();
                Reference reference = refType switch
                {
                    1 => new LinkReference(Guid.Parse(reader.ReadString())),
                    2 => new NullReference(),
                    3 => new RealNumberReference(reader.ReadDouble()),
                    4 => new SignedNumberReference(reader.ReadInt64()),
                    5 => new StringReference(reader.ReadString()),
                    6 => new UnsignedNumberReference(reader.ReadUInt64()),
                    _ => throw new NotImplementedException("Reference not implemented!")
                };
                block.References.Add(key, reference);
            }
            container.Add(block);
        }
        return container;
    }
    
}