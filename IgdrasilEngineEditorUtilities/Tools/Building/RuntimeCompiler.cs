using System.Reflection;

namespace IgdrasilEngineEditorUtilities.Tools.Building;

public static class RuntimeCompiler
{
    private static readonly List<Assembly> _assemblies = [];
    
    public static IReadOnlyList<Assembly> Assemblies => _assemblies;
    
    public static void Recompile()
    {
        
    }
}