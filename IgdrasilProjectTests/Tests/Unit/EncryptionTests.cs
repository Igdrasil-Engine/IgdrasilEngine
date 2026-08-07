using IgdrasilEngine.Engine.Network.Encryption;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class EncryptionTests
{
    private const int PackageSize = 1024;
    private const int PackageCount = 1024;
    private Random _random;
    private RealTimePacketCipher _encoder;
    private RealTimePacketCipher _decoder;

    [SetUp]
    public void Setup()
    {
        _random = new Random();
        _encoder = new RealTimePacketCipher();
        _decoder = new RealTimePacketCipher();
    }
    
    [Test]
    public void TestRtpcStream()
    {
        var key = RealTimePacketCipher.GenerateKey(_random);
        _encoder.SetKey(key);
        _decoder.SetKey(key);
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < PackageCount; i++)
                CheckStream(i);
            
        }
    }
    [Test]
    public void TestRtpcStreamWithSkips()
    {
        var key = RealTimePacketCipher.GenerateKey(_random);
        _encoder.SetKey(key);
        _decoder.SetKey(key);
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < PackageCount; i++)
                if (_random.NextFloat() < 0.1f)
                    CheckSkippedStream(i);
                else
                    CheckStream(i);
        }
    }
    [Test]
    public void TestRtpcStreamWithSwaps()
    {
        var key = RealTimePacketCipher.GenerateKey(_random);
        _encoder.SetKey(key);
        _decoder.SetKey(key);
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < PackageCount; i++)
                if (_random.NextFloat() < 0.1f)
                    CheckSwappedStream(i);
                else
                    CheckStream(i);
        }
    }
    [Test]
    public void TestRtpcBytes()
    {
        var key = RealTimePacketCipher.GenerateKey(_random);
        _encoder.SetKey(key);
        _decoder.SetKey(key);
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < PackageCount; i++)
                CheckBytes(i);
            
        }
    }
    [Test]
    public void TestRtpcBytesWithSkips()
    {
        var key = RealTimePacketCipher.GenerateKey(_random);
        _encoder.SetKey(key);
        _decoder.SetKey(key);
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < PackageCount; i++)
                if (_random.NextFloat() < 0.1f)
                    CheckSkippedBytes(i);
                else
                    CheckBytes(i);
        }
    }
    [Test]
    public void TestRtpcBytesWithSwaps()
    {
        var key = RealTimePacketCipher.GenerateKey(_random);
        _encoder.SetKey(key);
        _decoder.SetKey(key);
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < PackageCount; i++)
                if (_random.NextFloat() < 0.1f)
                    CheckSwappedBytes(i);
                else
                    CheckBytes(i);
        }
    }

    private void CheckStream(int index)
    {
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        for (var i = 0; i < PackageSize; i++)
            writer.Write(_random.NextByte());
        data.Position = 0;

        var encrypted = _encoder.Encrypt(data);
        var decrypted = _decoder.Decrypt(encrypted);
        data.Position = 0;
        
        Assert.That(
            decrypted,
            Is.Not.Null, 
            $"Error in {index}"
        );
        for (var i = 0; i < PackageSize; i++)
            Assert.That(
                decrypted.ReadByte(), 
                Is.EqualTo(data.ReadByte()),
                $"Error in {i}"
            );
        
    }
    private void CheckSkippedStream(int index)
    {
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        for (var i = 0; i < PackageSize; i++)
            writer.Write(_random.NextByte());
        data.Position = 0;
        
        using (var skip = new MemoryStream(BitConverter.GetBytes(0L)))
            _encoder.Encrypt(skip);
        
        var encrypted = _encoder.Encrypt(data);
        var decrypted = _decoder.Decrypt(encrypted);
        data.Position = 0;
        
        Assert.That(
            decrypted,
            Is.Not.Null, 
            $"Error in {index}"
        );
        for (var i = 0; i < PackageSize; i++)
            Assert.That(
                decrypted.ReadByte(), 
                Is.EqualTo(data.ReadByte()), 
                $"Error on {i} in {index}"
            );
    }
    private void CheckSwappedStream(int index)
    {
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        for (var i = 0; i < PackageSize; i++)
            writer.Write(_random.NextByte());
        data.Position = 0;
        
        var encrypted = _encoder.Encrypt(data);
        
        using (var skip = new MemoryStream(BitConverter.GetBytes(0L)))
            _decoder.Decrypt(_encoder.Encrypt(skip));
        
        var decrypted = _decoder.Decrypt(encrypted);
        Assert.That(
            decrypted,
            Is.Null, 
            $"Error in {index}"
        );
    }
    private void CheckBytes(int index)
    {
        var data = new byte[PackageSize];
        for (var i = 0; i < PackageSize; i++)
            data[i] = _random.NextByte();

        var encrypted = _encoder.Encrypt(data);
        var decrypted = _decoder.Decrypt(encrypted);
        
        Assert.That(
            decrypted,
            Is.Not.Null, 
            $"Error in {index}"
        );
        for (var i = 0; i < PackageSize; i++)
            Assert.That(
                decrypted[i], 
                Is.EqualTo(data[i]), 
                $"Error on {i} in {index}"
            );
        
    }
    private void CheckSkippedBytes(int index)
    {
        var data = new byte[PackageSize];
        for (var i = 0; i < PackageSize; i++)
            data[i] = _random.NextByte();
        
        _encoder.Encrypt(BitConverter.GetBytes(0L));
        
        var encrypted = _encoder.Encrypt(data);
        var decrypted = _decoder.Decrypt(encrypted);
        
        Assert.That(
            decrypted,
            Is.Not.Null, 
            $"Error in {index}"
        );
        for (var i = 0; i < PackageSize; i++)
            Assert.That(
                decrypted[i], 
                Is.EqualTo(data[i]), 
                $"Error on {i} in {index}"
            );
    }
    private void CheckSwappedBytes(int index)
    {
        var data = new byte[PackageSize];
        for (var i = 0; i < PackageSize; i++)
            data[i] = _random.NextByte();
        
        var encrypted = _encoder.Encrypt(data);
        
        _decoder.Decrypt(_encoder.Encrypt(BitConverter.GetBytes(0L)));
        
        var decrypted = _decoder.Decrypt(encrypted);
        Assert.That(
            decrypted,
            Is.Null, 
            $"Error in {index}"
        );
    }
}