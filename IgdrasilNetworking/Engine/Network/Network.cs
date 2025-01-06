using IgdrasilEngine.Engine.Network.Transports;

namespace IgdrasilEngine.Engine.Network;

public static class Network
{
    public static bool IsServer { get; private set; }
    public static int Port { get; private set; }
    public static ITransport Transport { get; private set; }

    public static void StartServer(ITransport transport, int port)
    {
        IsServer = true;
        Port = port;
        Transport = transport;
        transport.StartServer(port);
    }
    
    public static void StartClient(ITransport transport, int port, string address)
    {
        IsServer = false;
        Port = port;
        Transport = transport;
        transport.StartClient(address, port);
    }
}