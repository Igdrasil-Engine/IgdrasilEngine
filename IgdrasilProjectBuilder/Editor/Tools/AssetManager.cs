using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.Utils.Trees;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public static class AssetManager
{
    private static AssetIndex _currentIndex = new(Directory.GetCurrentDirectory());

    public static string AssetDir
    {
        get => _currentIndex.AssetDirectory;
        set => _currentIndex = new AssetIndex(value);
    }

    internal static Tree<string, Asset> Assets => _currentIndex.Assets;

    internal static AssetIndex CurrentIndex => _currentIndex;

    public static void UpdateAssetRegistry(Func<IEnumerable<string>, int> conflictResolver) =>
        _currentIndex.Synchronize(conflictResolver);

    public static string ToAssetPath(string path) => _currentIndex.ToAssetPath(path);

    public static string FromAssetPath(string path) => _currentIndex.FromAssetPath(path);

    public static YamlMappingNode? GetProperties(string path) => _currentIndex.GetProperties(path);

    public static Guid? GetGuid(string path) => _currentIndex.GetGuid(path);

    public static void ChangeGuid(string path, Guid guid) => _currentIndex.ChangeGuid(path, guid);

    public static void Move(string from, string to) => _currentIndex.Move(from, to);

    public static void Delete(string file) => _currentIndex.Delete(file);

    public static void Add(string path, Guid guid) => _currentIndex.Add(path, guid);

    public static void SaveAssetRegistry(string path) => _currentIndex.Save(path);

    public static void LoadAssetRegistry(string path) => _currentIndex.Load(path);

    public static IReadOnlyTree<string, Asset> GetAssets() => _currentIndex.Assets;

    public static (AssetBundle? bundle, string type) Deserialize(string path) => AssetIndex.Deserialize(path);

    public class Asset
    {
        public Guid Guid;
        public string Hash;
        public YamlMappingNode Properties;

        public Asset(Guid guid, string hash, YamlMappingNode properties)
        {
            Guid = guid;
            Hash = hash;
            Properties = properties;
        }

        public void Deconstruct(out Guid guid, out string hash, out YamlMappingNode properties)
        {
            guid = Guid;
            hash = Hash;
            properties = Properties;
        }

        protected bool Equals(Asset other)
        {
            return Guid.Equals(other.Guid) && Hash == other.Hash && Properties.Equals(other.Properties);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Asset)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Guid, Hash, Properties);
        }
    }
}
