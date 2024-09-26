namespace IgdrasilEngineEditor.Tools.Engine;

public class EngineVersionData
{
    public string Name { get; }
    public string Version { get; }
    public IReadOnlyList<string> Packages { get; }

    public EngineVersionData(string name, string version, IEnumerable<string> packages)
    {
        Name = name;
        Version = version;
        Packages = packages.ToList();
    }
}