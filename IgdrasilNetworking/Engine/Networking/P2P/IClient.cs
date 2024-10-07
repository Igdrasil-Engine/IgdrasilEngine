namespace IgdrasilEngine.Engine.Networking.P2P;

public interface IClient<T>
{
    public void Connect(string address, int port);
    public void Disconnect();
    public void Send(T message);
    public event Action<T>? Receive;
    public void Close();
}