namespace IgdrasilEngine.Engine.Network.Sockets;

public interface IServer
{
    public event Action<Message> Receive;
}