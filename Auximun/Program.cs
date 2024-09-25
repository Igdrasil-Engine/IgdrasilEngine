
using IgdrasilAuto.Engine;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

var root = Directory.GetCurrentDirectory();

foreach (var file in Directory.GetFiles($"{root}/Data", "*.bin", SearchOption.AllDirectories))
    IgdrasilLoader.AddPackagePath(file);

IgdrasilLoader.DeserializePackages(new AssetBundleBinarySerializer());
IgdrasilLoader.Run(Guid.Parse(""));