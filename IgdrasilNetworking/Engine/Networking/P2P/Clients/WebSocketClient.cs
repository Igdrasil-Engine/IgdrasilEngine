
using WebSocketSharp;

namespace IgdrasilEngine.Engine.Networking.P2P.Clients;

public class WebSocketClient<T> : IClient<T>
{
    private readonly IMessageEncoder<T> _encoder;
    private readonly string[] _protocols;
    private WebSocket? _socket;

    public WebSocketClient(IMessageEncoder<T> encoder, params string[] protocols)
    {
        _encoder = encoder;
        _protocols = protocols;
    }

    public void Connect(string address, int port)
    {
        _socket = new WebSocket(address + ":" + port, _protocols);
        _socket.OnMessage += OnMessage;
        _socket.Connect();
    }

    public void Disconnect()
    {
        _socket?.Close();
        _socket = null;
    }

    public void Send(T message) =>
        _socket?.Send(_encoder.Encode(message));

    public void Close() => _socket?.Close();
    

    private void OnMessage(object? sender, MessageEventArgs messageEventArgs) =>
        Receive?.Invoke(_encoder.Decode(messageEventArgs.RawData));

    public event Action<T>? Receive;
}