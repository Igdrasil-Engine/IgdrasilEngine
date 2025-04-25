namespace IgdrasilEngine.Engine.Network;

public interface ICipher
{
    public Stream Encrypt(Stream data);
    public Stream? Decrypt(Stream data);

    public byte[] Encrypt(byte[] data)
    {
        using var input = new MemoryStream();
        input.Write(data, 0, data.Length);
        input.Position = 0;
        using var output = Encrypt(input);
        return ((MemoryStream)output).ToArray();
    }
    public byte[]? Decrypt(byte[] data)
    {
        using var input = new MemoryStream();
        input.Write(data, 0, data.Length);
        input.Position = 0;
        using var output = Decrypt(input);
        return ((MemoryStream?)output)?.ToArray();
    }
}