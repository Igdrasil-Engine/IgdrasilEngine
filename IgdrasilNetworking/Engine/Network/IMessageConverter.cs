using System.ComponentModel;

namespace IgdrasilEngine.Engine.Network;

public interface IMessageConverter<T> where T : GameObject
{
    public byte[] Encode(T obj);
    public T Decode(byte[] data);
}