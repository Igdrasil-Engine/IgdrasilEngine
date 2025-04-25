namespace IgdrasilEngine.Engine.Network;

public interface ITransport : IDisposable
{

    public void StartServer(int port);
    public void StartClient(string address, int port);
    
    public void Stop();
    
    public bool Send(byte[] data);
    public event Action<string, byte[], Action<byte[]>>? OnDataReceived;
}