namespace IgdrasilEngine.Engine.IO.Serializables;

public interface IBinarySerializable
{
    byte[] Serialize();
    void Deserialize(byte[] data);
}