namespace IgdrasilEngine.Engine.Network.KeyProviders;

public class DirectBindKeyProvider : IKeyProvider
{
    private byte[] key;

    public Task Start(bool server) => Task.CompletedTask;

    public Task<byte[]> GetKey(string address) => Task.FromResult(key);

    public Task<bool> SendKey(string address, byte[] key)
    {
        this.key = key;
        return Task.FromResult(true);
    }

    public Task Stop() => Task.CompletedTask;
}