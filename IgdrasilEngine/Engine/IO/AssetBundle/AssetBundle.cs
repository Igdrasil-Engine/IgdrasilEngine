using System.Collections;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Utils;
using static System.Text.Encoding;
using Convert = System.Convert;

namespace IgdrasilEngine.Engine.IO.AssetBundle;

public class AssetBundle : IEnumerable<BundleDataBlock>
{
    public Dictionary<string, Type> Types { get; } = new();
    private readonly Dictionary<Guid, BundleDataBlock> _blocks = new();

    
    public void Add(BundleDataBlock block) => _blocks[block.GUID] = block;

    public bool TryAdd(BundleDataBlock block) => _blocks.TryAdd(block.GUID, block);

    public bool Remove(Guid guid) => _blocks.Remove(guid);

    public void Clear() => _blocks.Clear();
    public BundleDataBlock this[Guid guid] => _blocks[guid];
    public int Length => _blocks.Count;
    public IEnumerable<Guid> GUIDs => _blocks.Keys;

    public void Serialize<T>(T value) where T : GameObject => Serialize(value.GUID, value);

    public void Serialize<T>(Guid guid, T value)
    {
        var blocks = new Dictionary<object, BundleDataBlock>();
        Serialize(typeof(T), guid, value, blocks);
        blocks.Clear();
    }
    public void Serialize(Guid guid, object value)
    {
        var blocks = new Dictionary<object, BundleDataBlock>();
        Serialize(value.GetType(), guid, value, blocks);
        blocks.Clear();
    }
    public void Serialize(Type type, Guid guid, object value, IDictionary<object, BundleDataBlock> blocks)
    {
        try
        {
            string key;
            if (Types.ContainsValue(type)) key = Types.First(pair => pair.Value == type).Key;
            else
            {
                key = type.Name;
                var count = 0;
                while (Types.ContainsKey(key)) key = $"{type.Name}_{++count}";
                Types.Add(key, type);
            }

            if (value.GetType().FullName!.Contains("System.Collections.Generic.KeyValuePair`2"))
            {
                var block = new BundleDataBlock(guid, key)
                {
                    References =
                    {
                        ["key"] = GenerateReference(value.GetType()
                            .GetField("key", MemberType.AllInstance)!.GetValue(value), blocks),
                        ["value"] = GenerateReference(value.GetType()
                            .GetField("value", MemberType.AllInstance)!.GetValue(value), blocks)
                    }
                };
                blocks[value] = block;
                Add(block);
            }
            else if (value is IBinarySerializable binarySerializable)
            {
                var block = new BundleDataBlock(guid, key)
                {
                    References =
                    {
                        ["data"] = GenerateReference(binarySerializable.Serialize(), blocks)
                    }
                };
                blocks[value] = block;
                Add(block);
            }
            else
            {
                var block = new BundleDataBlock(guid, key);
                blocks[value] = block;
                foreach (var info in type.GetFields(MemberType.AllInstance))
                {
                    if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
                    var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
                    block.References[attribute.Name ?? info.Name] =
                        GenerateReference(info.GetValue(value), blocks);
                }

                foreach (var info in type.GetProperties(MemberType.AllInstance))
                {
                    if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
                    var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
                    block.References[attribute.Name ?? info.Name] =
                        GenerateReference(info.GetValue(value), blocks);
                }

                if (value is IAssetSerializable assetSerializable)
                    assetSerializable.Serialize(block, this, blocks);

                Add(block);
            }
        }
        catch (Exception e)
        {
            throw new AssetBundleException(this, "Serialization error!", e);
        }
    }
    
    public IReference GenerateReference(object? obj, IDictionary<object, BundleDataBlock> blocks)
    {
        if (obj != null && blocks.TryGetValue(obj, out var b))
            return new LinkReference(b.GUID);
        
        return obj switch
        {
            null => new NullReference(),
            bool value => new SignedNumberReference(Convert.ToInt64(value)),
            sbyte value => new SignedNumberReference(value),
            short value => new SignedNumberReference(value),
            int value => new SignedNumberReference(value),
            long value => new SignedNumberReference(value),
            
            byte value => new SignedNumberReference(value),
            ushort value => new UnsignedNumberReference(value),
            uint value => new UnsignedNumberReference(value),
            ulong value => new UnsignedNumberReference(value),
            
            float value => new RealNumberReference(value),
            double value => new RealNumberReference(value),
            Enum @enum => new StringReference(@enum.ToString()),
            Type type => new StringReference(Convert.ToBase64String(UTF8.GetBytes(
                type.AssemblyQualifiedName ?? type.FullName ?? type.Name))),
            Guid guid => new LinkReference(guid),
            byte[] value => new StringReference(Convert.ToBase64String(
                Compression.DeflateCompress(value, CompressionLevel.Optimal))),
            IConvertible value => new StringReference(value.ToString(CultureInfo.InvariantCulture)),
            Array value => GenerateArrayReference(value, blocks),
            IList value => GenerateArrayReference(value, blocks),
            IDictionary value => GenerateArrayReference(value, blocks),
            GameObject value => GenerateLinkReference(value, blocks, value.GUID),
            _ => GenerateLinkReference(obj, blocks, Guid.NewGuid())
        };
    }

    private ArrayReference GenerateArrayReference(IEnumerable value,
        IDictionary<object, BundleDataBlock> blocks)
    {
        var reference = new ArrayReference();
        foreach (var obj in value)
            reference.References.Add(GenerateReference(obj, blocks));
        
        return reference;
    }

    private IReference GenerateLinkReference(object obj, 
        IDictionary<object, BundleDataBlock> blocks, Guid guid)
    {
        var reference = new LinkReference(guid);
        Serialize(obj.GetType(), guid, obj, blocks);
        return reference; 
    }

    public object Deserialize(Guid guid)
    {
        var dictionary = new Dictionary<Guid, object>();
        var value = Deserialize(guid, dictionary);
        dictionary.Clear();
        return value;
    }

    public bool TryDeserialize(Guid guid, out object? obj)
    {
        if (_blocks.ContainsKey(guid))
        {
            obj = Deserialize(guid);
            return true;
        }
        obj = null;
        return false;
    }
    public object Deserialize(Guid guid, IDictionary<Guid, object> objects)
    {
        try
        {
            if (objects.TryGetValue(guid, out var obj)) return obj;
            var block = this[guid];

            obj = Types[block.Type].CreateInstance(true);
            objects.Add(guid, obj);
            if (obj is GameObject gameObject) gameObject.GUID = guid;

            if (obj.GetType().FullName!.Contains("System.Collections.Generic.KeyValuePair`2"))
            {
                obj.GetType().GetField("key", MemberType.AllInstance)!.SetValue(obj,
                    block.References["key"].Get(obj.GetType().GenericTypeArguments[0], g => Deserialize(g, objects)));
                obj.GetType().GetField("value", MemberType.AllInstance)!.SetValue(obj,
                    block.References["value"].Get(obj.GetType().GenericTypeArguments[1], g => Deserialize(g, objects)));
            }
            else if (typeof(IBinarySerializable).IsAssignableFrom(Types[block.Type]))
            {
                if (block.References["data"]
                        .Get(typeof(byte[]), g => Deserialize(g, objects)) is byte[] data)
                    ((IBinarySerializable)obj).Deserialize(data);
            }
            else
            {
                foreach (var info in Types[block.Type].GetFields(MemberType.AllInstance))
                {
                    if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
                    var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;

                    var o = block.References[attribute.Name ?? info.Name]
                        .Get(info.FieldType, g => Deserialize(g, objects));
                    try
                    {
                        info.SetValue(obj, o);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            info.SetValue(obj, Convert.ChangeType(o, info.FieldType));
                        }
                        catch (Exception e)
                        {
                            throw new FormatException($"Unable to convert field {info} of {obj}", e);
                        }
                    }
                }

                foreach (var info in Types[block.Type].GetProperties(MemberType.AllInstance))
                {
                    if (!Attribute.IsDefined(info, typeof(SerializableFieldAttribute))) continue;
                    var attribute = info.GetCustomAttribute<SerializableFieldAttribute>()!;
                    var o = block.References[attribute.Name ?? info.Name]
                        .Get(info.PropertyType, g => Deserialize(g, objects));
                    try
                    {
                        info.SetValue(obj, o);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            info.SetValue(obj, Convert.ChangeType(o, info.PropertyType));
                        }
                        catch (Exception e)
                        {
                            throw new FormatException($"Unable to convert property {info} of {obj}", e);
                        }
                    }
                }

                if (typeof(IAssetSerializable).IsAssignableFrom(Types[block.Type]))
                    ((IAssetSerializable)obj).Deserialize(block, this, objects);
            }

            return obj;
        }
        catch (Exception e)
        {
            throw new AssetBundleException(this, "Deserialization error!", e);
        }
    }


    public string ToString(IAssetBundleSerializer serializer) => UTF8.GetString(serializer.Serialize(this));

    public IEnumerator<BundleDataBlock> GetEnumerator() => _blocks.Values.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}