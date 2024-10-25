using System.Net;
using System.Net.Sockets;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.Networking;

public class Broadcast<T>
{
    private readonly IMessageEncoder<T> _encoder;
    private UdpClient? _socket;
    private bool _running;

    public Broadcast(IMessageEncoder<T> encoder)
    {
        _encoder = encoder;
    }

    public void Start(int port)
    {
        _socket = new UdpClient(port);
        _socket.EnableBroadcast = true;
        _running = true;
        TaskManager.AddTask(new UdpTask(this));
    }

    public void Stop()
    {
        _socket?.Close();
        _running = false;

    }

    public void Send(T message, int port)
    {
        _socket?.Send(_encoder.Encode(message), new IPEndPoint(IPAddress.Broadcast, port));
    }

    public event Action<T>? Receive;
    
    private class UdpTask : ITask
    {
        private readonly Broadcast<T> _client;

        public UdpTask(Broadcast<T> client)
        {
            _client = client;
        }

        public bool NeedWait { get => false; set => throw new NotImplementedException(); }
        public void Execute()
        {
            var endPoint = new IPEndPoint(IPAddress.Broadcast, 0);
            var data = _client._socket?.Receive(ref endPoint);
            if (data != null) _client.Receive?.Invoke(_client._encoder.Decode(data));
            if (_client._running) TaskManager.AddTask(this);
        }

        public bool CanExecute() => true;

        public bool IsExpired() => false;
    }
}