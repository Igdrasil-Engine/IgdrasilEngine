using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using IgdrasilAuto.Engine;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.CRC;
using OmnioFramework;

namespace Auximun.PackageLoader;

public static class PackageLoader
{
    private const string GameVersion = "1.0.0";
    private static readonly List<IAdditionalPackage> PackageList = new();
    public static IReadOnlyList<IAdditionalPackage> Packages => PackageList;
    
    public static void LoadPackages(string root)
    {
        foreach (var directory in Directory.EnumerateDirectories(root))
            LoadPackage(directory);
    }
    
    public static void LoadPackage(string directory)
    {
        var files = Directory.EnumerateFiles(directory, 
            "package.json", SearchOption.AllDirectories).ToArray();
        
        switch (files.Length)
        {
            case 0:
                throw new FileNotFoundException("The package.json file was not found in the directory!");
            case > 1:
                throw new FileNotFoundException("Multiple package.json files were found in the directory!");
        }
        var info = JsonUtils.Deserialize<PackageInfo>(File.ReadAllText(files[0]));
        if (info is null)
            throw new FormatException("The package.json file could not be deserialized!");

        if (!new Regex(info.GameVersion).IsMatch(GameVersion))
            throw new ApplicationException("Package cannot be loaded on this version!");
        
        var stream = new MemoryStream();
        LoadAssemblies(directory, info, stream);
        LoadAssets(directory, info, stream);
        if (info.Checksum != null && info.Checksum != CRC32.Compute(stream))
            throw new ArgumentException("Checksum mismatch!");

        // var simpleObjects = Directory.EnumerateFiles(directory, "*.json", SearchOption.AllDirectories);
        // foreach (var objects in simpleObjects)
        // {
        //     
        // }
    }

    private static void LoadAssemblies(string directory, PackageInfo info, MemoryStream stream)
    {
        var dlls = Directory.EnumerateFiles(directory, "*.dll", SearchOption.AllDirectories);
        foreach (var dll in dlls)
        {
            stream.Write(File.ReadAllBytes(dll));
            var packages = Assembly.LoadFile(dll).GetTypes().Where(type => 
                typeof(IAdditionalPackage).IsAssignableFrom(type) && type is { IsInterface: false, IsAbstract: false });
            foreach (var packageType in packages)
            {
                IAdditionalPackage? package;
                try {
                    package = Activator.CreateInstance(packageType, true) as IAdditionalPackage;
                } catch (MissingMethodException) {
                    package = RuntimeHelpers.GetUninitializedObject(packageType) as IAdditionalPackage;
                }
                if (package == null) continue;
                package.PackageInfo = info;
                PackageList.Add(package);
            }
        }
    }

    private static void LoadAssets(string directory, PackageInfo info, MemoryStream stream)
    {
        if (info.AssetEntrypoint == null || info.AssetEncoding == null) return;
        var assets = Directory.EnumerateFiles(directory, "*.asset", SearchOption.AllDirectories);
        foreach (var asset in assets)
        {
            stream.Write(File.ReadAllBytes(asset));
            IgdrasilLoader.AddPackagePath(asset);
        }

        IgdrasilLoader.DeserializePackages(info.AssetEncoding.ToLower() switch
        {
            "xml" => new AssetBundleXmlSerializer(),
            "yaml" => new AssetBundleYamlSerializer(),
            "json" => new AssetBundleJsonSerializer(),
            "binary" => new AssetBundleBinarySerializer(),
            "compressed" => new AssetBundleCompressedSerializer(CompressionLevel.Optimal),
            "encrypted" => new AssetBundleEncryptedSerializer(CompressionLevel.Optimal, 
                Encryption.CreateKey(info.Name), 
                Encryption.CreateIV(info.Name)), 
            // TODO: Secure Key and IV generation algorithm
            _ => throw new FormatException("The asset encoding is not supported.")
        });
        IgdrasilLoader.Unpack(Guid.Parse(info.AssetEntrypoint));
    }
}