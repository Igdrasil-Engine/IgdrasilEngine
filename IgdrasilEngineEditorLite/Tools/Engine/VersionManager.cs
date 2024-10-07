using System.Collections.Generic;
using Microsoft.IO;

namespace IgdrasilEngineEditor.Tools.Engine;

public class VersionManager
{
    private static readonly string EngineVersionsPath = $@"{Directory.GetCurrentDirectory()}\Engine\Versions";
    private static readonly List<EngineVersionData> _engineVersions = new();
    public static IEnumerable<EngineVersionData> EngineVersions => _engineVersions;

    public static void Initialize()
    {
        foreach (var file in Directory.GetFiles(EngineVersionsPath, "version.yaml", SearchOption.AllDirectories))
        {
            
        } 
            
    }
    
}