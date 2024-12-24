using System.Net;
using System.Net.Sockets;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.Network.Transports;

public class TcpTransport : ITransport
{
    public static int BufferSize { get; set; } = 1024;
    
    private TcpClient? _client;
    private TcpListener? _listener;
    private byte[] buffer = new byte[BufferSize];


    public void StartServer(int port)
    {
        if (_client != null) return;
        _listener = new TcpListener(IPAddress.Parse("127.0.0.1"), port);
        _listener.Start();
        List<TcpClient> clients = [];
        Action task = null;
        task = () =>
        {
            clients.Add(_listener.AcceptTcpClient());
            TaskManager.AddTask(task);
        };
        TaskManager.AddTask(task);
        
        task = null;
        task = () =>
        {
            foreach (var client in clients)
                ReceiveMessage(client);
            TaskManager.AddTask(task);
        };
        TaskManager.AddTask(task);
    }

    public void StartClient(string address, int port)
    {
        if (_listener != null) return;
        _client = new TcpClient(address, port);
        
        Action task = null;
        task = () => {
            ReceiveMessage(_client);
            TaskManager.AddTask(task);
        };
        TaskManager.AddTask(task);
    }
    
    private void ReceiveMessage(TcpClient client)
    {
        var size = client.GetStream().Read(buffer);
        if (size <= 0) return;
        OnDataReceived?.Invoke(buffer[..size], bytes => Send(client, bytes));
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

    public event Action<byte[], Action<byte[]>>? OnDataReceived;

    public void Dispose()
    {
        _client?.Close();
        _listener?.Stop();
    }
}