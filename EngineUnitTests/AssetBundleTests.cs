using IgdrasilEngine.Editor.IO.Serializables;
using IgdrasilEngine.Engine.IO.AssetBundle.References;

namespace EngineUnitTests;
using IgdrasilEngine.Editor;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

[TestFixture]
public class Tests
{
    [Test]
    public void TestBinarySerializable()
    {
        var bundle = new AssetBundle();
        var guid = Guid.NewGuid();
        var value = new BinaryTest(17, "hello");
        bundle.Serialize(guid, value);

        var serializer = new AssetBundleYamlSerializer();
        bundle = serializer.Deserialize(serializer.Serialize(bundle));
        Console.WriteLine(bundle.ToString(serializer));
        
        Assert.That(bundle.Deserialize(guid), Is.EqualTo(value));
    }
    
    [Test]
    public void TestAssetSerializable()
    {
        var bundle = new AssetBundle();
        var guid = Guid.NewGuid();
        var value = new AssetTest(17, "hello");
        bundle.Serialize(guid, value);

        var serializer = new AssetBundleYamlSerializer();
        bundle = serializer.Deserialize(serializer.Serialize(bundle));
        Console.WriteLine(bundle.ToString(serializer));
        
        Assert.That(bundle.Deserialize(guid), Is.EqualTo(value));
    }
    
    public class BinaryTest : IBinarySerializable
    {
        private string Name;
        private int Number;
        public BinaryTest(int number, string name)
        {
            Number = number;
            Name = name;
        }
        public byte[] Serialize()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(Name);
            writer.Write(Number);
            return stream.ToArray();
        }

        public void Deserialize(byte[] data)
        {
            using var stream = new MemoryStream(data);
            using var reader = new BinaryReader(stream);
            Name = reader.ReadString();
            Number = reader.ReadInt32();
        }

        public override string ToString()
        {
            return $"{Name} - {Number}";
        }

        protected bool Equals(BinaryTest other)
        {
            return Name == other.Name && Number == other.Number;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((BinaryTest)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Number);
        }
    }
    public class AssetTest : IAssetSerializable
    {
        private string Name;
        private int Number;
        public AssetTest(int number, string name)
        {
            Number = number;
            Name = name;
        }

        public void Serialize(BundleDataBlock block, AssetBundle bundle)
        {
            block.References.Add("name", new StringReference(Name));
            block.References.Add("number", new SignedNumberReference(Number));
        }

        public void Deserialize(BundleDataBlock block, AssetBundle bundle)
        {
            Name = block.References["name"].Get(typeof(string), null) as string;
            Number = (int) block.References["number"].Get(typeof(int), null);
        }
       

        public override string ToString()
        {
            return $"{Name} - {Number}";
        }

        protected bool Equals(AssetTest other)
        {
            return Name == other.Name && Number == other.Number;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((AssetTest)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Number);
        }
    }
}