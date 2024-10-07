using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using IgdrasilAuto.Editor.Tools;
using IgdrasilEditorLite.Tools.Building.Actions;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.SceneManagement;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Locator;
using SearchOption = System.IO.SearchOption;

namespace IgdrasilEditorLite.Tools.Building;

public static class ProjectManager
{
    private static string _path = "";
    private static string _name = "";
    private static string _engineVersion = "";
    private static Project? _project;
    private static List<IBuildAction>? _pipeline;
    
    public static string? Name => _project == null ? null : _name;
    public static string? ProjectPath => _project == null ? null : _path;
    public static string? EngineVersion => _project == null ? null : _engineVersion;

    public static bool IsProjectLoaded => _project != null;
    public static Project? Project => _project;

    public static void Init()
    {
        var instance = MSBuildLocator.QueryVisualStudioInstances().MaxBy(x => x.Version);
        MSBuildLocator.RegisterInstance(instance);
    }
    public static void Create(string path, string name, string engineVersion)
    {
        Unload();
        _path = path;
        _name = name;
        _engineVersion = engineVersion;
        
        _project = new Project(ProjectCollection.GlobalProjectCollection);
        _pipeline = [ new BuildProject() ];
        
        _project.SetProperty("OutputType", "Exe");
        _project.SetProperty("Nullable", "enable");
        _project.SetProperty("EngineVersion", engineVersion);
        
        // _project.AddItem("Reference", $@"{EngineVersionsPath}\{version}\IgdrasilEngine.dll");
        var assetDir = $@"{_path}\Assets";
        Directory.CreateDirectory($@"{assetDir}\Scenes");
        AssetManager.AssetDir = assetDir;

        var scenePath = $@"{assetDir}\Scenes\Sample Scene.scene";
        var bundle = new AssetBundle();
        var scene = new Scene();
        bundle.Serialize(scene);
        File.WriteAllBytes(scenePath, new AssetBundleYamlSerializer().Serialize(bundle));
        Update(_ => 0);
        var relScenePath = AssetManager.ToAssetPath(scenePath);
        AssetManager.ChangeGuid(relScenePath, scene.GUID);
        var properties = AssetManager.GetProperties(relScenePath);
        properties.Add("Type", "Container");
        properties.Add("Serializer", "YAML");

        Save();
    }
    public static void Load(string path)
    {
        Unload();
        var files = Directory.GetFiles(path, "*.csproj", SearchOption.AllDirectories);
        if (files.Length != 1) return;
        
        _name = Path.GetFileNameWithoutExtension(files[0]);
        _path = path;
        _project = ProjectCollection.GlobalProjectCollection.LoadProject(files[0]);
        _engineVersion = _project.GetPropertyValue("EngineVersion");
        AssetManager.LoadAssetRegistry($@"{_path}\registry.yaml");
        AssetManager.AssetDir = $@"{_path}\Assets";

        LoadPipeline();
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
        
        _project.SetProperty("TargetFramework", "net7.0");
        _project.Save($@"{_path}\{_name}.csproj");
        SavePipeline();
    }
    public static void Unload()
    {
        if (_project == null) return;
        Save();
        ProjectCollection.GlobalProjectCollection.UnloadProject(_project);
        _project = null;
    }

    public static void Rename(string newName)
    {
        if (_project == null) return;
        _name = newName;
        Save();
    }
    
    

    public static void Build()
    {
        if (_project == null) return;
        if (_pipeline == null) return;
        Save();
        
        var env = new Dictionary<string, object?>
        {
            { "Name", Name },
            { "Path", ProjectPath },
            { "Project", Project },
            { "Engine Version", EngineVersion }
        };
        foreach (var action in _pipeline)
            action.Execute(env);
        env.Clear();
    }

    
    private static void LoadPipeline()
    {
        var array = JsonNode.Parse(File.ReadAllText($@"{_path}\pipeline.json"))?.AsArray();
        if (array == null) throw new FileNotFoundException();
        _pipeline = [];
        foreach (var node in array)
        {
            var type = Type.GetType(node?.AsObject()["Type"]?.GetValue<string>() 
                                    ?? throw new FileFormatException()) ?? throw new FileFormatException();
            var action = node.AsObject()["Data"]?.Deserialize(type) as IBuildAction;
            if (action == null) throw new FileFormatException();
            _pipeline.Add(action);
        }
    }
    private static void SavePipeline()
    {
        var array = new JsonArray();
        _pipeline?.ForEach(action =>
        {
            var type = action.GetType();
            array.Add(new JsonObject([
                new KeyValuePair<string, JsonNode?>("Type", type.AssemblyQualifiedName ?? type.FullName ?? type.Name),
                new KeyValuePair<string, JsonNode?>("Data", JsonSerializer.SerializeToNode(action))
            ]));
        });
        File.WriteAllText($@"{_path}\pipeline.json", array.ToJsonString(new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        }));
    }
}