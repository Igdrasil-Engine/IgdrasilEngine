using System.Net;
using System.Net.Sockets;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.Networking.P2P.Servers;

public class TcpServer<T> : IServer<T>
{
    private readonly IMessageEncoder<T> _encoder;
    private readonly TcpListener _listener;
    private bool _running;

    public TcpServer(IMessageEncoder<T> encoder, int port)
    {
        _encoder = encoder;
        _listener = new TcpListener(IPAddress.Any, port);
    }
    public void Start()
    {
        _running = true;
        _listener.Start();
        TaskManager.AddTask(new TcpTask(this, 1024));
    }

    public void Stop()
    {
        _listener.Stop();
        _running = false;

    }
    public event Action<T, Action<T>>? Receive;

    public class TcpTask : ITask
    {
        private readonly TcpServer<T> _server;
        private readonly int _size;

        public TcpTask(TcpServer<T> server, int size)
        {
            _server = server;
            _size = size;
        }

        public bool NeedWait { get => false; set => throw new NotImplementedException(); }
        public void Execute()
        {
            if (_server._listener.Pending())
                TaskManager.AddTask(new TcpServingTask(_server, _server._listener.AcceptTcpClient(), _size));
            if (_server._running) TaskManager.AddTask(this);
        }

        public bool CanExecute() => true;

        public bool IsExpired() => false;
    }
    
    public class TcpServingTask : ITask
    {
        private readonly TcpServer<T> _server;
        private readonly TcpClient _client;
        private readonly byte[] _buffer;

        public TcpServingTask(TcpServer<T> server, TcpClient client, int size)
        {
            _server = server;
            _client = client;
            _buffer = new byte[size];
        }

        public bool NeedWait { get => false; set => throw new NotImplementedException(); }
        public void Execute()
        { 
            var stream = _client.GetStream();
            if (stream.DataAvailable)
            {
                var size = stream.Read(_buffer, 0, _buffer.Length);
                _server.Receive?.Invoke(
                    _server._encoder.Decode(_buffer[..size]),
                    message =>
                    {
                        var data = _server._encoder.Encode(message);
                        stream.Write(data, 0, data.Length);
                        stream.Flush();
                    });
            }

            if (_server._running) TaskManager.AddTask(this);
        }

        public bool CanExecute() => true;

        public bool IsExpired() => false;
    }
}