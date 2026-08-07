using IgdrasilEngine.Engine.Network.Encryption;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Network.Transports;

public class RtpcEncryptedTransport : ITransport
{
    private ITransport _transport;
    private readonly IKeyProvider _provider;
    private readonly Dictionary<string, RealTimePacketCipher> _ciphers = new();
    private string _address;

    public ITransport Transport
    {
        get => _transport;
        set
        {
            _transport.OnDataReceived -= OnReceived;
            _transport = value;
            _transport.OnDataReceived += OnReceived;
        }
    }
    
    public RtpcEncryptedTransport(ITransport transport, IKeyProvider provider)
    {
        _provider = provider;
        _transport = transport;
        _transport.OnDataReceived += OnReceived;
    }


    public void StartServer(int port)
    {
        _address = "127.0.0.1";
        Transport.StartServer(port);
        _provider.Start(true).Wait();
    }

    public void StartClient(string address, int port)
    {
        _address = address;
        Transport.StartClient(address, port);
        _provider.Start(false).Wait();
        var key = RealTimePacketCipher.GenerateKey(Random.Shared);
        _provider.SendKey(address, key).Wait();
        _ciphers[address] = new RealTimePacketCipher();
        _ciphers[address].SetKey(key);
    }

    public void Stop()
    {
        Transport.Stop();
        _provider.Stop().Wait();
    }

    public bool Send(byte[] data)
    {
        var cipher = GetCipher(_address);
        return Transport.Send(cipher.Encrypt(data));
    }
    public event Action<string, byte[], Action<byte[]>>? OnDataReceived;
    private void OnReceived(string address, byte[] data, Action<byte[]> send)
    {
        var cipher = GetCipher(address);
        var msg = cipher.Decrypt(data);
        if (msg == null)
        {
            Network.Logger.Warning("Received swapped packet!");
            return;
        }
        OnDataReceived?.Invoke(address, msg, content => send(cipher.Encrypt(content)));
    }

    private RealTimePacketCipher GetCipher(string address)
    {
        if (_ciphers.TryGetValue(address, out var cipher)) return cipher;
        var key = _provider.GetKey(address);
        key.Wait();
        _ciphers[address] = new RealTimePacketCipher();
        _ciphers[address].SetKey(key.Result);
        return _ciphers[address];
    }

    public void Dispose() => Transport.Dispose();
}