using System.Text;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Network.KeyProviders;
using IgdrasilEngine.Engine.Network.Transports;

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