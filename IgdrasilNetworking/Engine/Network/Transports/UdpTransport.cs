using System.Net;
using System.Net.Sockets;
using IgdrasilEngine.Engine.Runtime.Task;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Network.Transports;

public class UdpTransport : ITransport
{
    public static int BufferSize { get; set; } = 1024;

    private bool _running;
    private UdpClient? _client;
    private bool _isClient;
    public void StartServer(int port)
    {
        _client = new UdpClient(port, AddressFamily.InterNetwork);
        Action task = null!;
        _running = true;
        new Thread(ReceiveMessage).Start();
    }

    public void StartClient(string address, int port)
    {
        StartServer(0);
        _client?.Connect(address, port);
        _isClient = true;
    }

    public void Stop()
    {
        _running = false;
        _client?.Close();
        _client = null;
    }

    public bool Send(byte[] data)
    {
        if (_client == null) return false;
        if (_isClient)
        {
            _client.Send(data, data.Length);
            return true;
        }
        else
        {
            // TODO: Multicast message
            return true;
        }
    }

    public event Action<string, byte[], Action<byte[]>>? OnDataReceived;


    private async void ReceiveMessage()
    {
        while (_client != null && _running)
            try {

                var result = await _client.ReceiveAsync();
                OnDataReceived?.Invoke(
                    result.RemoteEndPoint.Address.ToString(),
                    result.Buffer,
                    bytes => _client?.Send(bytes, bytes.Length, result.RemoteEndPoint)
                );
            } catch (Exception e) { }
        
    }

    public void Dispose()
    {
        _running = false;
        _client?.Close();
        _client?.Dispose();
        _client = null;
    }
}