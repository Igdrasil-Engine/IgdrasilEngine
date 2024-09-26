using System.IO.Compression;
using IgdrasilEngine.Editor;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Editor.Drawables;
using IgdrasilEngine.Editor.IO.Serializables;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Tilemap;
using IgdrasilEngine.Engine.Tilemap.Collision;
using IgdrasilEngine.Engine.UI.Systems;

namespace EngineUnitTests;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

[TestFixture]
public class AssetBundleTests
{
    private IAssetBundleSerializer _serializer;

    [SetUp]
    public void Setup()
    {
        _serializer = new AssetBundleYamlSerializer();
        // _serializer = new AssetBundleBinarySerializer();
        // _serializer = new AssetBundleCompressedSerializer(CompressionLevel.Optimal);
    }

    [Test]
    public void TestSerializable()
    {
        var bundle = new AssetBundle();
        
        var binary = Guid.NewGuid();
        var binaryTest = new BinaryTest(17, "hello");
        bundle.Serialize(binary, binaryTest);
        
        var asset = Guid.NewGuid();
        var assetTest = new AssetTest(13, "world");
        bundle.Serialize(asset, assetTest);

        bundle = _serializer.Deserialize(_serializer.Serialize(bundle));
        Console.WriteLine(bundle.ToString(_serializer));
        
        Assert.Multiple(() =>
        {
            Assert.That(bundle.Deserialize(binary), Is.EqualTo(binaryTest));
            Assert.That(bundle.Deserialize(asset), Is.EqualTo(assetTest));
        });
    }

    private class BinaryTest : IBinarySerializable
    {
        private string _name;
        private int _number;
        public BinaryTest(int number, string name)
        {
            _number = number;
            _name = name;
        }
        public byte[] Serialize()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(_name);
            writer.Write(_number);
            return stream.ToArray();
        }

        public void Deserialize(byte[] data)
        {
            using var stream = new MemoryStream(data);
            using var reader = new BinaryReader(stream);
            _name = reader.ReadString();
            _number = reader.ReadInt32();
        }

        public override string ToString()
        {
            return $"{_name} - {_number}";
        }

        protected bool Equals(BinaryTest other)
        {
            return _name == other._name && _number == other._number;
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
            return HashCode.Combine(_name, _number);
        }
    }
    private class AssetTest : IAssetSerializable
    {
        private string _name;
        private int _number;
        public AssetTest(int number, string name)
        {
            _number = number;
            _name = name;
        }

        public void Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks)
        {
            block.References.Add("name", new StringReference(_name));
            block.References.Add("number", new SignedNumberReference(_number));
        }

        public void Deserialize(BundleDataBlock block, AssetBundle bundle, IDictionary<Guid, object> objects)
        {
            _name = block.References["name"].Get(typeof(string), null) as string;
            _number = (int) block.References["number"].Get(typeof(int), null);
        }
       

        public override string ToString()
        {
            return $"{_name} - {_number}";
        }

        protected bool Equals(AssetTest other)
        {
            return _name == other._name && _number == other._number;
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
            return HashCode.Combine(_name, _number);
        }
    }

    [Test]
    public void TestDictionarySerialization()
    {
        var bundle = new AssetBundle();
        var guid = Guid.NewGuid();
        var value = new DictionaryTest
        {
            ["hello"] = 17,
            ["world"] = 13
        };
        bundle.Serialize(guid, value);
        
        bundle = _serializer.Deserialize(_serializer.Serialize(bundle));
        Console.WriteLine(bundle.ToString(_serializer)); 
        
        Assert.That(bundle.Deserialize(guid), Is.EqualTo(value));
    }
    private class DictionaryTest
    {
        [SerializableField("dict")] private readonly Dictionary<string, int> _data = new();
        
        public int this[string key] { get => _data[key]; set => _data[key] = value; }
        public bool ContainsKey(string key) => _data.ContainsKey(key);
        public void Remove(string key) => _data.Remove(key);

        protected bool Equals(DictionaryTest other)
        {
            if (_data.Count != other._data.Count) return false;
            return other._data.All(kvp => _data[kvp.Key] == kvp.Value);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((DictionaryTest)obj);
        }

        public override int GetHashCode()
        {
            return _data.GetHashCode();
        }
    }

    [Test]
    public void TestSceneSerialization()
    {
        var bundle = new AssetBundle();
        var material = new Material("Unlit");
        var scene = new Scene();
        scene.Systems.Add(new Renderer());
        scene.Systems.Add(new ButtonController());

        var collection1 = new Collection();
        var transform = AddComponent(collection1, "bottle", new Vector2(0, 0), null);
        scene.Collections["next1"] = collection1;
        var collection2 = new Collection();
        AddComponent(collection2, "coin", new Vector2(2, 2), null);
        collection1.Collections["next"] = collection2;

        collection1 = new Collection();
        AddComponent(collection1, "coin", new Vector2(0, 4), transform);
        scene.Collections["next2"] = collection1;


        var bvhDraw = new Collection();
        var entity = new Entity();
        entity.AddComponent(new Transform());
        var transformBvhDrawable = new RectBVHDrawable<Transform>
        {
            BVH = scene.Transforms,
            Color = Colors.Red
        };
        entity.AddComponent(new RectBVHRenderData<Transform>
        {
            Drawable = transformBvhDrawable,
            ZIndex = -2.1f
        });
        var colliderBvhDrawable = new RectBVHDrawable<AbstractBoxCollider>
        {
            BVH = Physics.GetColliders(),
            Color = Colors.Blue
        };
        entity.AddComponent(new RectBVHRenderData<AbstractBoxCollider>
        {
            Drawable = colliderBvhDrawable,
            ZIndex = -2
        });
        bvhDraw.Entities.Add(entity);
        scene.Collections["bvh"] = bvhDraw;


        collection1 = new Collection();
        var camera = new Entity();
        var t = new Transform()
        {
            Position = new Vector2(0, 0)
        };
        camera.AddComponent(t);
        camera.AddComponent(new CameraState
        {
            Viewport = new Viewport(t, CameraProjections.Orthographic,
                new Vector2I(1280, 720), 40, -10, 10)
        });

        collection1.Entities.Add(camera);
        collection1.Systems.Add(new Camera());
        scene.Collections["camera"] = collection1;


        collection1 = new Collection
        {
            // ExecuteParentSystems = false // Not need after tilemap render pipeline rewrite
        };
        var tilemapEntity = new Entity();
        tilemapEntity.AddComponent(new Transform
        {
            Scale = new Vector2(2, 2)
        });
        var tilemap = new Tilemap<TileWithColliders>
        {
            Material = material,
            ZIndex = 1,
            GridSize = new Vector2(1, 1)
        };
        tilemap.AddTileToTilemap("coin", new TileWithColliders("coin",
            new Box2(0.2f, 0.2f, 0.8f, 0.8f), new[]
            {
                new TileCollider()
            }));
        tilemap.AddTileToTilemap("bottle", new TileWithColliders("bottle",
            new Box2(0.2f, 0.2f, 0.8f, 0.8f), new[]
            {
                new TileCollider()
            }));
        for (var y = -3; y <= 3; y++)
        for (var x = -3; x <= 3; x++)
            tilemap.SetTile(new Vector2I(x, y), (x + y) % 2 == 0 ? "coin" : "bottle");
        tilemapEntity.AddComponent(tilemap);
        collection1.Entities.Add(tilemapEntity);
        collection1.Systems.Add(new TilemapColliderController());

        scene.Collections["tilemap"] = collection1;

        bundle.Serialize(scene);
        var data = _serializer.Serialize(bundle);
        bundle = _serializer.Deserialize(data);
        File.WriteAllBytes(@"D:\Projects\C#Projects\Auximun\EngineUnitTests\TestData\test.scene", data);
        Console.WriteLine(bundle.ToString(_serializer));

        Assert.That(bundle.Deserialize(scene.GUID), Is.EqualTo(scene));
    }

    private Transform AddComponent(Collection s, string tex, Vector2 pos, Transform? parent)
    {
        var entity = new Entity();

        var t = new Transform(parent)
        {
            Position = pos,
            Rotation = 0,
            Scale = new Vector2(1.3f, 1.3f),
            Center = new Vector2(0, 0)
        };
        entity.AddComponent(t);

        var drawable = new Sprite
        {
            TextureName = tex,
            UV = new Box2(0.2f, 0.2f, 0.8f, 0.8f)
        };
        entity.AddComponent(new SpriteRenderData
        {
            Sprite = drawable
        });
        var boxCollider = new BoxCollider()
        {
            // Scale = new Vector2(0.6f, 0.6f)
        };
        entity.AddComponent(boxCollider);
        var colliderDrawable = new BoxColliderDrawable
        {
            Collider = boxCollider,
            Color = Colors.Green
        };
        entity.AddComponent(new BoxColliderRenderData
        {
            Drawable = colliderDrawable
        });
        s.Entities.Add(entity);
        return t;
    }
}