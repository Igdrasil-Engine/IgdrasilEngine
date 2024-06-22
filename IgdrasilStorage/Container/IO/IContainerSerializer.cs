namespace IgdrasilEngine.Engine.IO.Container;

public interface IContainerSerializer
{
    public byte[] Serialize(UniversalObjectContainer container);
    public UniversalObjectContainer? Deserialize(byte[] data);
}