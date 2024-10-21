using System.Data;
using System.IO;
using IgdrasilEngine.Engine.IO;

namespace IgdrasilEditorLite.Tools.Engine;

public static class VersionManager
{
    private static readonly string EngineVersionsPath = $@"{Directory.GetCurrentDirectory()}\Engine\Versions";
    private static readonly Dictionary<EngineVersionData, string?> Versions = [];
    public static IReadOnlyList<EngineVersionData> EngineVersions => Versions.Keys.ToList();
    public static void Initialize()
    {
        Console.WriteLine(@"Initializing Engine Version Library...");
        Console.WriteLine(@$"Path: {EngineVersionsPath}");
        foreach (var file in Directory.GetFiles(EngineVersionsPath, "version.json", SearchOption.AllDirectories))
        {
            var data = JsonUtils.Deserialize<EngineVersionData>(File.ReadAllText(file));
            if (data != null) Versions.Add(data, Path.GetDirectoryName(file));
        } 
    }

    public static EngineVersionData GetEngineVersion(string version)
    {
        try
        {
            return EngineVersions.First(x => x.Version == version);
        } catch {
            throw new VersionNotFoundException($"Version {version} of Igdrasil Engine not found!");
        }
    }

    public static async Task<IEnumerable<string>> GetRemoteVersions()
    {
        return [];
    }
    public static async Task LoadRemoteVersion()
    {
        
    }

    public static string GetPackagePath(EngineVersionData version, string packageName) =>
        Path.Join(Versions[version], version.Packages.First(info => info.Name == packageName).Path);
}