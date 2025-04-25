namespace IgdrasilEngine.Engine.Network;

public interface IKeyProvider
{
    public Task Start(bool server);
    public Task<byte[]> GetKey(string address);
    public Task<bool> SendKey(string address, byte[] key);
    
    public Task Stop();
}