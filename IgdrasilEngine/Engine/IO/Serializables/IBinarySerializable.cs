namespace IgdrasilEngine.Engine.IO.Serializables;

public interface IBinarySerializable
{
    public byte[] Serialize();
    public void Deserialize(byte[] data);
}