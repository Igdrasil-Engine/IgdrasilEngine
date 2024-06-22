namespace IgdrasilEngine.Engine.IO;

using Container;

public interface IContainerSerializer
{
    public byte[] Serialize(UniversalObjectContainer container);
    public UniversalObjectContainer? Deserialize(byte[] data);
}