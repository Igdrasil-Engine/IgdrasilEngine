using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.ResourceTree;
using YamlDotNet.RepresentationModel;

namespace IgdrasilAuto.Editor.Tools;

public static class AssetManager
{
    public static string AssetDir = Directory.GetCurrentDirectory();
    
    internal static readonly ResourceTree<Asset> Assets = new(null);
    
    public static void UpdateAssetRegistry(Func<IEnumerable<string>, int> conflictResolver)
    {
        List<string> conflictFiles = new();
        
        var files = Directory.GetFiles(AssetDir, "*", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            var rel = ToAssetPath(file);
            string hash;
            using(var stream = File.OpenRead(file))
                hash = Hash.GenerateSha256(stream);
            
            if (Assets.TryGetValue(rel, out var value))
                value.Hash = hash;
            else
            {
                conflictFiles.Clear();
                foreach (var (key, (_, h, _)) in Assets)
                    if (hash == h && !files.Contains(FromAssetPath(key)))
                        conflictFiles.Add(key);

                if (conflictFiles.Count > 0)
                {
                    var key = conflictFiles.Count > 1 ? conflictFiles[conflictResolver.Invoke(conflictFiles)] : conflictFiles[0];
                    Assets[rel] = new Asset(Assets[key].Guid, hash, Assets[key].Properties);
                    Assets.Remove(key);
                }
                else Assets.Add(rel, new Asset(Guid.NewGuid(), hash, new YamlMappingNode()));
            }
        }
        
        foreach (var key in Assets.Branches.Where(key => !Path.Exists(FromAssetPath(key))))
            Assets.Remove(key);
    }

    public static string ToAssetPath(string path)
    {
        return Path.GetRelativePath(AssetDir, path);
    }
    public static string FromAssetPath(string path)
    {
        return Path.GetFullPath(path, AssetDir);
    }

    public static YamlMappingNode? GetProperties(string path)
    {
        return Assets[path]?.Properties;
    }
    public static void ChangeGuid(string path, Guid guid)
    {
        if (Assets[path] == null) return;
        Assets[path].Guid = guid;
    }
    public static void Move(string from, string to)
    {
        Assets[to] = Assets[from];
        Assets.Remove(from);
        File.Move(from, to);
    }
    public static void Delete(string file)
    {
        Assets.Remove(file);
        File.Delete(file);
    }

    public static void SaveAssetRegistry(string path)
    {
        var node = new YamlMappingNode();
        
        foreach (var (key, (guid, hash, data)) in Assets)
            node.Add(key, new YamlMappingNode
            {
                { "Guid", guid.ToString() },
                { "Hash", hash },
                { "Data", data }
            });
        
        
        using var writer = new StreamWriter(path);
        new YamlStream { new YamlDocument(node) }.Save(writer, false);
    }
    public static void LoadAssetRegistry(string path)
    {
        var stream = new YamlStream();
        using(var reader = new StreamReader(path))
            stream.Load(reader);
        
        foreach (var document in stream.Documents)
        {
            if (document.RootNode is not YamlMappingNode assets) continue;
            foreach (var (key, value) in assets)
            {
                if (key is not YamlScalarNode assetPath || assetPath.Value == null) continue;
                if (value is not YamlMappingNode assetData) continue;
                if (assetData["Guid"] is not YamlScalarNode guidNode 
                    || !Guid.TryParse(guidNode.Value, out var guid)) continue;
                if (assetData["Hash"] is not YamlScalarNode hashNode 
                    || hashNode.Value == null) continue;
                if (assetData["Data"] is not YamlMappingNode data) continue;
                
                Assets[assetPath.Value] = new Asset(guid, hashNode.Value, data);
            }
        }
    }
    
    public static IReadOnlyResourceTree<Asset> GetAssets() => Assets;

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