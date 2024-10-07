namespace IgdrasilEngine.Engine.Networking;

public interface IMessageEncoder<T>
{
    public byte[] Encode(T data);
    public T Decode(byte[] data);
}