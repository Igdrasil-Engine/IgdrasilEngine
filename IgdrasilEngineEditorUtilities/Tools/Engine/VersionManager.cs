using System.Data;
using Firebase.Database;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngineEditorUtilities.Tools.Firebase;

namespace IgdrasilEngineEditorUtilities.Tools.Engine;

public static class VersionManager
{
    private static readonly string EngineVersionsPath = $@"{Directory.GetCurrentDirectory()}\Engine\Versions";
    private static readonly Dictionary<EngineVersionData, string?> Versions = [];
    public static IReadOnlyList<EngineVersionData> EngineVersions => Versions.Keys.ToList();
    public static void Initialize()
    {
        Console.WriteLine("Initializing Engine Version Library...");
        Console.WriteLine($"Path: {EngineVersionsPath}");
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

    public static async Task<IEnumerable<EngineVersionData>> GetRemoteVersions() => 
        (await GetRemoteVersionObjects()).Select(o => o.Object);
    public static async Task LoadRemoteVersion(EngineVersionData data)
    {
        var objects = await GetRemoteVersionObjects();
        foreach (var obj in objects)
            if (Equals(obj.Object, data))
            {
                
                var client = new HttpClient();
                var path = Path.Join(EngineVersionsPath, obj.Key);
                foreach (var info in obj.Object.Packages)
                    foreach (var file in info.Files)
                    {
                        var url = await FirebaseUtils.Storage.Child($"versions/{obj.Key}/{file.Filepath.Replace(".dll", ".pkg")}")
                            .GetDownloadUrlAsync();
                        var fileData = await client.GetByteArrayAsync(url);

                        var filepath = Path.Join(path, file.Filepath);
                        Directory.CreateDirectory(Path.GetDirectoryName(filepath) ?? path);
                        await EngineVersionData.PackedFile.WriteAsync(filepath, file.Type, fileData);
                    }
                
                if (obj.Key == await obj.Object.VerifierAsync(path))
                {
                    Versions.Add(obj.Object, path); 
                    Console.WriteLine($"Version {data} loaded successfully!");
                }
                else
                {
                    Directory.Delete(path, true); 
                    Console.WriteLine($"Version {data} loading error!");
                }
                return;
            }
        Console.WriteLine($"Version {data} was not found!");
    }
    
    private static async Task<IEnumerable<FirebaseObject<EngineVersionData>>> GetRemoteVersionObjects() => 
        await FirebaseUtils.Database.Child("versions").OnceAsync<EngineVersionData>();
    
    public static string GetPackagePath(EngineVersionData version, string packageName)
    {
        var packageInfo = version.Packages.First(info => info.Name == packageName);
        return Path.Join(Versions[version], packageInfo.Files[packageInfo.MainFileIndex].Filepath);
    }
}