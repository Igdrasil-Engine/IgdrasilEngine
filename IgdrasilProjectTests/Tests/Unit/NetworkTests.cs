using System.Text;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Network.KeyProviders;
using IgdrasilEngine.Engine.Network.Transports;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class NetworkTests
{
    
    [Test]
    public void TestTcpTransport()
    {
        var logger = Igdrasil.GetLogger("TestTcpTransport");
        const int port = 22423;
        var server = new TcpTransport();
        server.OnDataReceived += (address, data, send) =>
        {
            logger.Info($"[Server] Msg from {address}: {Encoding.UTF8.GetString(data)}");
            send.Invoke(data);
        };
        server.StartServer(port);
        var client = new TcpTransport();
        client.OnDataReceived += (address, data, send) => 
            logger.Info($"[Client] Msg from {address}: {Encoding.UTF8.GetString(data)}");
        client.StartClient("127.0.0.1", port);
        client.Send("Hello World! "u8.ToArray());
        for (var i = 0; i < 16; i++)
            client.Send(Encoding.UTF8.GetBytes($"Message {i}! "));
        
        Thread.Sleep(1_000);
        client.Stop();
        server.Stop();
    }

    [Test]
    public void TestUdpTransport()
    {
        var logger = Igdrasil.GetLogger("TestUdpTransport");
        const int port = 22424;
        var server = new UdpTransport();
        server.OnDataReceived += (address, data, send) =>
        {
            logger.Info($"[Server] Msg from {address}: {Encoding.UTF8.GetString(data)}");
            send.Invoke(data);
        };
        server.StartServer(port);
        var client = new UdpTransport();
        client.OnDataReceived += (address, data, send) =>
            logger.Info($"[Client] Msg from {address}: {Encoding.UTF8.GetString(data)}");
        client.StartClient("localhost", port);
        client.Send("Hello World! "u8.ToArray());
        for (var i = 0; i < 16; i++)
            client.Send(Encoding.UTF8.GetBytes($"Message {i}! "));
        
        Thread.Sleep(1_000);
        client.Stop();
        server.Stop();
    }
    
    [Test]
    public void TestRtcpOverTcpTransport()
    {
        var logger = Igdrasil.GetLogger("TestRtcpOverTcpTransport");
        const int port = 22425;
        var provider = new DirectBindKeyProvider();
        var server = new RtpcEncryptedTransport(new TcpTransport(), provider);
        server.OnDataReceived += (address, data, send) =>
        {
            logger.Info($"[Server] Msg from {address}: {Encoding.UTF8.GetString(data)}");
            send.Invoke(data);
        };
        server.StartServer(port);
        var client = new RtpcEncryptedTransport(new TcpTransport(), provider);
        client.OnDataReceived += (address, data, send) => 
            logger.Info($"[Client] Msg from {address}: {Encoding.UTF8.GetString(data)}");
        client.StartClient("127.0.0.1", port);
        client.Send("Hello World! "u8.ToArray());
        for (var i = 0; i < 16; i++)
        {
            Thread.Sleep(1);
            client.Send(Encoding.UTF8.GetBytes($"Message {i}! "));
        }
        
        Thread.Sleep(1_000);
        client.Stop();
        server.Stop();
    }
    [Test]
    public void TestRtcpOverUdpTransport()
    {
        var logger = Igdrasil.GetLogger("TestRtcpOverUdpTransport");
        const int port = 22426;
        var provider = new DirectBindKeyProvider();
        var server = new RtpcEncryptedTransport(new UdpTransport(), provider);
        server.OnDataReceived += (address, data, send) =>
        {
            logger.Info($"[Server] Msg from {address}: {Encoding.UTF8.GetString(data)}");
            send.Invoke(data);
        };
        server.StartServer(port);
        var client = new RtpcEncryptedTransport(new UdpTransport(), provider);
        client.OnDataReceived += (address, data, send) =>
            logger.Info($"[Client] Msg from {address}: {Encoding.UTF8.GetString(data)}");
        client.StartClient("localhost", port);
        client.Send("Hello World! "u8.ToArray());
        for (var i = 0; i < 16; i++)
            client.Send(Encoding.UTF8.GetBytes($"Message {i}! "));
        

        Thread.Sleep(1_000);
        client.Stop();
        server.Stop();
    }
}