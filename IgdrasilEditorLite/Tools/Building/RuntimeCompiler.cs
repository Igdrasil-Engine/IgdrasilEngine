using System.Reflection;

namespace IgdrasilEditorLite.Tools.Building;

public static class RuntimeCompiler
{
    private static readonly List<Assembly> _assemblies = [];
    
    public static IReadOnlyList<Assembly> Assemblies => _assemblies;
    
    public static void Recompile()
    {
        
    }
}