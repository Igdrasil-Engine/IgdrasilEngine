using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using IgdrasilAuto.Editor.Tools;
using IgdrasilEditorLite.Tools.Building.Graph;
using IgdrasilEditorLite.Tools.Building.Graph.Nodes.Operations;
using IgdrasilEditorLite.Tools.Engine;
using IgdrasilEditorLite.ViewModels;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Locator;
using YamlDotNet.RepresentationModel;
using SearchOption = System.IO.SearchOption;

namespace IgdrasilEditorLite.Tools.Building;

public static class ProjectManager
{
    private static ProjectCollection? _projectCollection;
    
    private static string _path = "";
    private static string _name = "";
    private static EngineVersionData _engineVersion;
    private static Project? _project;
    private static readonly List<Assembly> _assemblies = [];

    public static BuildGraph? Graph { get; private set; }

    public static IReadOnlyList<Assembly> Assemblies => _assemblies;
    public static string? Name => _project == null ? null : _name;
    public static string? ProjectPath => _project == null ? null : _path;
    public static EngineVersionData? EngineVersion => _project == null ? null : _engineVersion;

    public static bool IsProjectLoaded => _project != null;
    public static Project? Project => _project;

    public static void Init()
    {
        var instance = MSBuildLocator.QueryVisualStudioInstances().MaxBy(x => x.Version);
        MSBuildLocator.RegisterInstance(instance);
        VersionManager.Initialize();
    }

    public static void Create(string path, string name, Func<EngineVersionData> versionGetter)
    {
        Unload();
        _projectCollection ??= new ProjectCollection();
        
        _path = path;
        _name = name;
        _engineVersion = versionGetter.Invoke();

        _project = new Project(_projectCollection);
        Graph = new BuildGraph();
        Graph.Add(new BuildProject());

        _project.SetProperty("TargetFramework", "net7.0");
        _project.SetProperty("OutputType", "Exe");
        _project.SetProperty("Nullable", "enable");
        _project.SetProperty("EngineVersion", _engineVersion.Version);
        _project.SetProperty("RootNamespace", _name);

        AddEnginePackage("IgdrasilEngine");
        var assetDir = Path.GetFullPath("Assets", _path);
        Directory.CreateDirectory(assetDir);
        AssetManager.AssetDir = assetDir;
        Save();
    }

    public static void Load(string path)
    {
        Unload();
        _projectCollection ??= new ProjectCollection();
        
        var files = Directory.GetFiles(path, "*.csproj", SearchOption.AllDirectories);
        if (files.Length != 1) return;

        _name = Path.GetFileNameWithoutExtension(files[0]);
        _path = path;
        _project = _projectCollection.LoadProject(files[0]);
        _engineVersion = VersionManager.GetEngineVersion(_project.GetPropertyValue("EngineVersion"));
        AssetManager.LoadAssetRegistry(Path.GetFullPath("registry.yaml", _path));
        AssetManager.AssetDir = Path.GetFullPath("Assets", _path);
        LoadPipeline();

        foreach (var item in _project.GetItems("Reference"))
            Console.WriteLine(item.EvaluatedInclude);
    }

    public static void Update(Func<IEnumerable<string>, int> conflictResolver)
    {
        AssetManager.UpdateAssetRegistry(conflictResolver);
        Save();
    }

    public static void Save()
    {
        if (_project == null) return;
        AssetManager.SaveAssetRegistry($@"{_path}\registry.yaml");

        _project.Save($@"{_path}\{_name}.csproj");
        SavePipeline();
    }

    public static void Unload()
    {
        Save();
        UnloadWithoutSave();
    } 
    public static void UnloadWithoutSave()
    {
        if (_project == null) return;
        _projectCollection.UnloadProject(_project);
        _project = null;
        
        _projectCollection.Dispose();
        _projectCollection = null;
    }

    public static bool AddEnginePackage(string name)
    {
        if (_project == null) return false;
        if (_project.GetItems("Reference").Any(x => x.EvaluatedInclude == name)) return false;
        if (_engineVersion.Packages.All(info => info.Name != name)) return false;

        _project.AddItem("Reference", name, [
            new KeyValuePair<string, string>("HintPath", VersionManager.GetPackagePath(_engineVersion, name))
        ]);
        return true;
    }

    public static bool AddLibraryReference(string name, string path)
    { 
        if (_project == null) return false;
        _project.AddItem("Reference", name, [
            new KeyValuePair<string, string>("HintPath", path)
        ]);
        return true;
    }
    public static bool AddProjectReference(string path)
    {
        if (_project == null) return false;
        _project.AddItem("ProjectReference", path);
        return true;
    }
    public static bool AddNugetPackage(string name, string version)
    {
        if (_project == null) return false;
        _project.AddItem("PackageReference", name , [ new KeyValuePair<string, string>("Version", version) ]);
        return true;
    }

    public static bool RemovePackage(PackageInfo? info)
    {
        if (_project == null || info == null) return false;
        var items = _project.GetItems(info.Type);
        var item = info.Type switch
        {
            "Reference" or "PackageReference" => items.FirstOrDefault(x => x?.EvaluatedInclude == info.Name, null),
            "ProjectReference" => items.FirstOrDefault(x => Path.GetFileName(x?.EvaluatedInclude) == info.Name, null),
            _ => null
        };
        if (item == null) return false;
        _project.RemoveItem(item);
        return true;
    }

    public static IEnumerable<PackageInfo> Packages => new[]
            {
                NuGetPackages.Select(x => new PackageInfo("PackageReference", x)),
                ProjectPackages.Select(x => new PackageInfo("ProjectReference", x)),
                LibraryPackages.Select(x => new PackageInfo("Reference", x))
            }.SelectMany(items => items);

    public static IEnumerable<string> NuGetPackages =>
        _project == null
            ? Array.Empty<string>()
            : _project.GetItems("PackageReference").Select(x => x.EvaluatedInclude);
    public static IEnumerable<string> ProjectPackages =>
        _project == null
            ? Array.Empty<string>()
            : _project.GetItems("ProjectReference").Select(x => x.EvaluatedInclude);
    public static IEnumerable<string> LibraryPackages =>
        _project == null
            ? Array.Empty<string>()
            : _project.GetItems("Reference").Select(x => x.EvaluatedInclude);


    public static void Rename(string newName)
    {
        if (_project == null) return;
        _name = newName;
        Save();
    }

    public static void LoadAssemblies()
    {
        if (_project == null) return;
        _assemblies.Clear();
        foreach (var item in _project.GetItems("Reference"))
            Console.WriteLine(item.EvaluatedInclude);
        // _assemblies.Add();
        _assemblies.AddRange(RuntimeCompiler.Assemblies);
    }

    public static void Build()
    {
        if (_project == null) return;
        if (Graph == null) return;
        Save();
        Graph.Execute();
    }


    private static void LoadPipeline()
    {
        try
        {
            var yaml = new YamlStream();
            using (var stream = File.Open($@"{_path}\pipeline.yaml", FileMode.Open))
            using (var reader = new StreamReader(stream))
                yaml.Load(reader);

            Graph = new BuildGraph();
            if (yaml.Documents[0].RootNode is not YamlMappingNode root
                || root.Children["Nodes"] is not YamlSequenceNode nodes
                || root.Children["Connections"] is not YamlSequenceNode connections)
                throw new FormatException();


            foreach (var node in nodes)
            {
                var typeBase64 = (node["Type"] as YamlScalarNode)?.Value ?? throw new FormatException();
                var type = Type.GetType(Encoding.UTF8.GetString(Convert.FromBase64String(typeBase64))) ??
                           throw new FormatException();
                BuildNode instance;
                try
                {
                    instance = Activator.CreateInstance(type, true)
                        as BuildNode ?? throw new FormatException();
                }
                catch (MissingMethodException)
                {
                    instance = RuntimeHelpers.GetUninitializedObject(type)
                        as BuildNode ?? throw new FormatException();
                }

                instance.Deserialize(Convert.FromBase64String(
                    (node["Data"] as YamlScalarNode)?.Value ?? throw new FormatException()));
                instance.Id = Guid.Parse((node["ID"] as YamlScalarNode)?.Value ?? throw new FormatException());

                var pos = node["Position"] as YamlMappingNode ?? throw new FormatException();
                instance.Position = new Vector2(
                    Convert.ToSingle((pos["X"] as YamlScalarNode)?.Value ?? throw new FormatException(),
                        CultureInfo.InvariantCulture),
                    Convert.ToSingle((pos["Y"] as YamlScalarNode)?.Value ?? throw new FormatException(),
                        CultureInfo.InvariantCulture)
                );
                Graph.Add(instance);
            }

            foreach (var connection in connections)
            {
                Graph.Connect(
                    Guid.Parse((connection["FromNode"] as YamlScalarNode)?.Value ?? throw new FormatException()),
                    int.Parse((connection["FromPort"] as YamlScalarNode)?.Value ?? throw new FormatException()),
                    Guid.Parse((connection["ToNode"] as YamlScalarNode)?.Value ?? throw new FormatException()),
                    int.Parse((connection["ToPort"] as YamlScalarNode)?.Value ?? throw new FormatException())
                );
            }
        }
        catch
        {
            Graph = new BuildGraph();
        }
    }

    private static void SavePipeline()
    {
        if (Graph == null) return;
        var nodes = new YamlSequenceNode();
        foreach (var node in Graph.GetNodes())
            nodes.Add(new YamlMappingNode
            {
                { "ID", node.Id.ToString() },
                {
                    "Position",
                    new YamlMappingNode
                    {
                        { "X", Convert.ToString(node.Position.X, CultureInfo.InvariantCulture) },
                        { "Y", Convert.ToString(node.Position.Y, CultureInfo.InvariantCulture) }
                    }
                },
                {
                    "Type", Convert.ToBase64String(Encoding.UTF8.GetBytes(
                        node.GetType().AssemblyQualifiedName ?? node.GetType().FullName ?? node.GetType().Name))
                },
                { "Data", Convert.ToBase64String(node.Serialize()) }
            });

        var connections = new YamlSequenceNode();
        foreach (var connection in Graph.GetConnections())
            connections.Add(new YamlMappingNode
            {
                { "FromNode", connection.FromId.ToString() },
                { "FromPort", connection.FromPort.ToString() },
                { "ToNode", connection.ToId.ToString() },
                { "ToPort", connection.ToPort.ToString() },
            });


        using var stream = File.Open($@"{_path}\pipeline.yaml", FileMode.Create);
        using var writer = new StreamWriter(stream);
        new YamlStream(new YamlDocument(new YamlMappingNode
        {
            { "Nodes", nodes },
            { "Connections", connections }
        })).Save(writer, false);
    }

    public class PackageInfo(string type, string name)
    {
        public string Type { get; } = type;
        public string Name { get; } = name;

        protected bool Equals(PackageInfo other)
        {
            return Type == other.Type && Name == other.Name;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((PackageInfo)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Type, Name);
        }
    }
}