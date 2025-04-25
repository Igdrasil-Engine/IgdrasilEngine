using System.Net;
using System.Net.Sockets;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.Network.Transports;

public class TcpTransport : ITransport
{
    public static int BufferSize { get; set; } = 1024;

    private bool _running;
    private TcpClient? _client;
    private TcpListener? _listener;
    private byte[] buffer = new byte[BufferSize];


    public void StartServer(int port)
    {
        if (_client != null) return;
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _running = true;
        List<TcpClient> clients = [];
        new Thread(() => {
            while (_running)
            {
                if (_listener.Pending())
                    clients.Add(_listener.AcceptTcpClient());
                foreach (var client in clients)
                    ReceiveMessage(client, ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString());
            }
        }).Start();
    }

    public void StartClient(string address, int port)
    {
        if (_listener != null) return;
        _client = new TcpClient(address, port);
        _running = true;
        new Thread(() => {
            while (_running)
                ReceiveMessage(_client, address);
        }).Start();
    }

    public void Stop()
    {
        _running = false;
        _client?.Close();
        _client = null;
        _listener?.Stop();
        _listener = null;
    }

    private void ReceiveMessage(TcpClient client, string address)
    {
        var stream = client.GetStream();
        if (!stream.DataAvailable) return;
        var size = stream.Read(buffer);
        if (size <= 0) return;
        OnDataReceived?.Invoke(
            address,
            buffer[..size], 
            bytes => Send(client, bytes)
        );
    }
    public bool Send(byte[] data)
    {
        if (_client != null)
        {
            Send(_client, data);
            return true;
        }
        if (_listener != null)
        {
            // TODO: Multicast message
            return true;
        }
        return false;
    }

    private static void Send(TcpClient client, byte[] data)
    {
        var stream = client.GetStream();
        stream.Write(data, 0, data.Length);
        stream.Flush();
    }

    public event Action<string, byte[], Action<byte[]>>? OnDataReceived;

    public void Dispose()
    {
        _running = false;
        _client?.Close();
        _client?.Dispose();
        _client = null;
        _listener?.Stop();
        _listener?.Dispose();
        _listener = null;
    }
}