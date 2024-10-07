using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using IgdrasilEngine.Engine.Utils;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngineEditor.Tools;

public static class AssetManager
{
    public static string AssetDir = Directory.GetCurrentDirectory();
    internal static readonly Dictionary<string, (Guid guid, string hash, YamlMappingNode properties)> Assets = new();
    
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
                Assets[rel] = (value.guid, hash, value.properties);
            else
            {
                conflictFiles.Clear();
                foreach (var (key, (_, h, _)) in Assets)
                    if (hash == h && !files.Contains(FromAssetPath(key)))
                        conflictFiles.Add(key);

                if (conflictFiles.Count > 0)
                {
                    var key = conflictFiles.Count > 1 ? conflictFiles[conflictResolver.Invoke(conflictFiles)] : conflictFiles[0];
                    Assets[rel] = (Assets[key].guid, hash, properties: Assets[key].properties);
                    Assets.Remove(key);
                }
                else Assets.Add(rel, (Guid.NewGuid(), hash, new YamlMappingNode()));
            }
        }
        
        foreach (var key in Assets.Keys.Where(key => !files.Contains(FromAssetPath(key))))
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

    public static YamlMappingNode GetProperties(string path)
    {
        return Assets[path].properties;
    }
    public static void ChangeGuid(string path, Guid guid)
    {
        var (_, hash, properties) = Assets[path];
        Assets[path] = (guid, hash, properties);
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
                
                Assets[assetPath.Value] = (guid, hashNode.Value, data);
            }
        }
    }
}