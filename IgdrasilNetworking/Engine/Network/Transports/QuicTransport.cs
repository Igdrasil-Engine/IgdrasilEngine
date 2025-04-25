namespace IgdrasilEngine.Engine.Network.Transports;

public class QuicTransport : ITransport
{
    public void Dispose()
    {
        // TODO release managed resources here
    }

    public void StartServer(int port)
    {
        throw new NotImplementedException();
    }

    public void StartClient(string address, int port)
    {
        throw new NotImplementedException();
    }

    public void Stop()
    {
        throw new NotImplementedException();
    }

    public bool Send(byte[] data)
    {
        throw new NotImplementedException();
    }

    public event Action<string, byte[], Action<byte[]>>? OnDataReceived;
}