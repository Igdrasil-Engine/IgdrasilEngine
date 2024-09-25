namespace IgdrasilEngine.Engine.Networking.Encoders;

public class CustomizableMessageEncoder<T> : IMessageEncoder<T>
{
    private readonly Func<T, byte[]> _encoder;
    private readonly Func<byte[], T> _decoder;
    
    public CustomizableMessageEncoder(Func<T, byte[]> encoder, Func<byte[], T> decoder)
    {
        _encoder = encoder;
        _decoder = decoder;
    }
    
    public byte[] Encode(T data)
    {
        return _encoder.Invoke(data);
    }

    public T Decode(byte[] data)
    {
        return _decoder.Invoke(data);
    }
}