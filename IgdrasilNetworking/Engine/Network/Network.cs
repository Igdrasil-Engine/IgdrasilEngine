using IgdrasilEngine.Engine.Network.Transports;
using IgdrasilEngine.Engine.Utils.Logging;

namespace IgdrasilEngine.Engine.Network;

public static class Network
{
    internal static ILogger Logger { get; } = Igdrasil.GetLogger("Network");
    public static bool IsServer { get; private set; }
    public static bool IsStarted { get; private set; }
    public static int Port { get; private set; }
    private static ITransport Transport { get; set; } = new TcpTransport();
    private static string Address { get; set; } = "localhost";

    public static void StartServer(ITransport transport, int port)
    {
        IsServer = true;
        Port = port;
        Transport = transport;
        transport.StartServer(port);
        IsStarted = true;
    }
    
    public static void StartClient(ITransport transport, int port, string address)
    {
        IsServer = false;
        Port = port;
        Address = address;
        SetTransport(transport);
        transport.StartClient(address, port);
        IsStarted = true;
    }

    public static void SetTransport(ITransport transport)
    {
        if (transport == Transport) return;
        transport.Stop();
        
        transport.OnDataReceived -= OnReceived;
        Transport = transport;
        transport.OnDataReceived += OnReceived;
        
        if (!IsStarted) return;
        if (IsServer) transport.StartServer(Port);
        else transport.StartClient(Address, Port);
    }

    public static bool Send(byte[] data) => IsStarted && Transport.Send(data);
    public static event Action<string, byte[], Action<byte[]>>? OnDataReceived;
    
    private static void OnReceived(string address, byte[] data, Action<byte[]> send) => 
        OnDataReceived?.Invoke(address, data, send);
    
}