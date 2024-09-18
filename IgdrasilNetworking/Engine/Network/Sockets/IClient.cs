namespace IgdrasilEngine.Engine.Network.Sockets;

public interface IClient
{
    public void Connect();
    public void Send(string message);
    public event Action<Message>? Receive;
}