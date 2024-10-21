using Newtonsoft.Json;

namespace IgdrasilEditorLite.Tools.Engine;

public class EngineVersionData(string name, string version, IReadOnlyList<EngineVersionData.EnginePackageInfo> packages)
{
    [JsonProperty(Required = Required.Always)]
    public string Name { get; private set; } = name;
    [JsonProperty(Required = Required.Always)]
    public string Version { get; private set; } = version;
    [JsonProperty(Required = Required.Always)]
    public IReadOnlyList<EnginePackageInfo> Packages { get; private set; } = packages;

    public class EnginePackageInfo(string name, string description, string path)
    {
        public string Name { get; } = name;
        public string Description { get; } = description;
        public string Path { get; } = path;
    }
}