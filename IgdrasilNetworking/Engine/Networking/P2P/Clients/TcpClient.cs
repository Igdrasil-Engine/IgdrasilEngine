using System.Net.Sockets;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.Networking.P2P.Clients;

public class TcpClient<T> : IClient<T>
{
    private readonly IMessageEncoder<T> _encoder;
    private TcpClient? _socket;
    private bool _running;

    public TcpClient(IMessageEncoder<T> encoder)
    {
        _encoder = encoder;
    }

    public void Connect(string address, int port)
    {
        _socket = new TcpClient();
        TaskManager.AddTask(new TcpTask(this, 1024));
        _running = true;
    }

    public void Disconnect()
    {
        _socket?.Close();
        _socket = null;
    }

    public void Send(T message)
    {
        if (_socket == null) return;
        var stream = _socket.GetStream();
        var data = _encoder.Encode(message);
        stream.Write(data, 0, data.Length);
        stream.Flush();
    }

    public event Action<T>? Receive;
    public void Close()
    {
        _socket?.Close();
        _running = false;
    }


    private class TcpTask : ITask
    {
        private readonly TcpClient<T> _client;
        private readonly byte[] _buffer;

        public TcpTask(TcpClient<T> client, int size)
        {
            _client = client;
            _buffer = new byte[size];
        }

        public bool NeedWait { get => false; set => throw new NotImplementedException(); }
        public void Execute()
        {
            if (_client._socket != null)
            {
                var stream = _client._socket.GetStream();
                if (stream.DataAvailable)
                {
                    var size = stream.Read(_buffer, 0, _buffer.Length);
                    _client.Receive?.Invoke(_client._encoder.Decode(_buffer[..size]));
                }
            }

            if (_client._running) TaskManager.AddTask(this);
        }

        public bool CanExecute() => true;

        public bool IsExpired() => false;
    }
}