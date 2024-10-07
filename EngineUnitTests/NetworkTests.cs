using System.Text;
using IgdrasilEngine.Engine.Networking;
using IgdrasilEngine.Engine.Networking.Encoders;

namespace EngineUnitTests;

[TestFixture]
public class NetworkTests
{
    private IMessageEncoder<string> encoder;
    [SetUp]
    public void Setup()
    {
        encoder = new CustomizableMessageEncoder<string>(
            str => Encoding.UTF8.GetBytes(str),
            data => Encoding.UTF8.GetString(data)
        );
    }
    
    [Test]
    public void TestBroadcast()
    {
        var client1 = new Broadcast<string>(encoder);
        var client2 = new Broadcast<string>(encoder);
        
        client1.Receive += msg => Console.Write("Client 1: " + msg);
        client2.Receive += msg => Console.Write("Client 2: " + msg);
        
        client1.Start(11000);
        client2.Start(11001);
        
        client1.Send("Hello from 1", 11001);
        client2.Send("Hello from 2", 11000);
    }
    [Test]
    public void TestTcp()
    {
        
    }
}