using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.Utils;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public static class AssetManager
{
    private static readonly Dictionary<string, (Guid guid, string hash)> Assets = new();
    
    public static void UpdateAssetRegistry(string directory, Func<IEnumerable<string>, int> conflictResolver)
    {
        List<string> conflictFiles = new();
        var files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            string hash;
            using(var stream = File.OpenRead(file))
                hash = Hash.GenerateSha256(stream);
            
            if (Assets.TryGetValue(file, out var value))
                Assets[file] = (value.guid, hash);
            else
            {
                conflictFiles.Clear();
                foreach (var (key, (_, h)) in Assets)
                    if (hash == h && files.Contains(key))
                        conflictFiles.Add(key);

                if (conflictFiles.Count > 0)
                {
                    var key = conflictFiles.Count > 1 ? conflictFiles[conflictResolver.Invoke(conflictFiles)] : conflictFiles[0];
                    Assets[file] = (Assets[key].guid, hash);
                    Assets.Remove(key);
                }
                else Assets.Add(file, (Guid.NewGuid(), hash));
            }
        }
        
        foreach (var key in Assets.Keys.Where(key => !files.Contains(key)))
            Assets.Remove(key);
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
    
    public static UniversalObjectContainer BuildAssetBundle()
    {
        var container = new UniversalObjectContainer();
        
        return container;
    }

    public static void SaveAssetRegistry(string path)
    {
        var node = new YamlMappingNode();
        
        foreach (var (key, (guid, hash)) in Assets)
            node.Add(key, new YamlMappingNode
            {
                { "Guid", guid.ToString() },
                { "Hash", hash }
            });
        
        
        using var writer = new StreamWriter(path);
        new YamlStream { new YamlDocument(node) }.Save(writer);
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
                
                Assets[assetPath.Value] = (guid, hashNode.Value);
            }
        }
    }
}