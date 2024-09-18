using IgdrasilEngine.Engine.Network;
using IgdrasilEngine.Engine.Network.Sockets;

public class WebSocketServer : IServer
{
    public event Action<Message>? Receive;
}