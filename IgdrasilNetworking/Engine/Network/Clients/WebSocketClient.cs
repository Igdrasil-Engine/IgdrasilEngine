using IgdrasilEngine.Engine.Network.Sockets;
using WebSocketSharp;

namespace IgdrasilEngine.Engine.Network.Clients;

public class WebSocketClient : IClient
{
    private WebSocket _socket;
    public WebSocketClient(string url)
    {
        _socket = new WebSocket(url);
        _socket.OnMessage += (sender, args) =>
        {
            Receive?.Invoke(new Message());
        };
    }
    public void Connect()
    {
        _socket.Connect();
    }
    public void Send(string message)
    {
        _socket.Send(message);
    }

    public event Action<Message>? Receive;
}