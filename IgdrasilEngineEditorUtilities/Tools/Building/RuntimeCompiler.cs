using System.Reflection;
using System.Runtime.Loader;
using IgdrasilEngine.Editor.Tools;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using WebSocketSharp;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngineEditorUtilities.Tools.Building;

public static class RuntimeCompiler
{
    private static readonly AssemblyLoadContext AssemblyContext = new(null);
    
    public static Assembly? Assembly { get; private set; }
    
    public static bool Recompile()
    {
        var langVer = ProjectManager.Project?.GetPropertyValue("LangVersion");
        if (langVer is null or "") langVer = "latest";
        var parseOptions = new CSharpParseOptions(Enum.Parse<LanguageVersion>(langVer), DocumentationMode.None);
        
        
        var nullable = ProjectManager.Project?.GetPropertyValue("Nullable");
        if (nullable is null or "") nullable = "disable";
        
        var compilationOptions = new CSharpCompilationOptions(
            OutputKind.DynamicallyLinkedLibrary,
            allowUnsafe: ProjectManager.Project?.GetPropertyValue("AllowUnsafeBlocks") == "true",
            nullableContextOptions: Enum.Parse<NullableContextOptions>(nullable, true)
        );
        
        List<SyntaxTree> trees = [];
        foreach (var (rel, (_, _, properties)) in AssetManager.GetAssets())
            if ((properties["Type"] as YamlScalarNode)?.Value?.ToLower() == "code")
                trees.Add( CSharpSyntaxTree.ParseText(File.ReadAllText(AssetManager.FromAssetPath(rel)), parseOptions));

        List<MetadataReference> references = [];
        
        // TODO: Load references

        if (!TryCompile(trees, references, compilationOptions, out var assembly)) return false;
        Assembly = assembly;
        return true;
    }

       
    
    private static bool TryCompile(IEnumerable<SyntaxTree> trees, IEnumerable<MetadataReference> references, CSharpCompilationOptions options, out Assembly? assembly)
    {
        var compilation = CSharpCompilation.Create(Path.GetRandomFileName(), trees, references, options);

        using var memoryStream = new MemoryStream();
        var compilationResult = compilation.Emit(memoryStream);

        if (!compilationResult.Success)
        {
            var errors = compilationResult.Diagnostics.Where(diagnostic =>
                diagnostic.IsWarningAsError || diagnostic.Severity == DiagnosticSeverity.Error).ToList();
            foreach (var diagnostic in errors) Console.WriteLine(diagnostic);
            assembly = null;
            return false;
        }
        memoryStream.Seek(0, SeekOrigin.Begin);
        assembly = AssemblyContext.LoadFromStream(memoryStream);
        return true;
    }
}