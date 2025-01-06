namespace IgdrasilEngine.Engine.Network;

public interface ITransport : IDisposable
{

    public void StartServer(int port);
    public void StartClient(string address, int port);
    
    public bool Send(byte[] data);
    public event Action<byte[], Action<byte[]>>? OnDataReceived;
}