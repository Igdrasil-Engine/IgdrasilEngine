using System.IO;
using IgdrasilAuto.Editor;
using IgdrasilAuto.Editor.Tools;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.SceneManagement;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Framework;
using Microsoft.Build.Locator;
using SearchOption = System.IO.SearchOption;

namespace IgdrasilEngineEditor.Tools.Building;

public static class ProjectManager
{
    private static string _path = "";
    private static string _name = "";
    private static string _engineVersion = "";
    private static Project? _project;
    
    public static string? Name => _project == null ? null : _name;
    public static string? EngineVersion => _project == null ? null : _engineVersion;

    public static bool IsProjectLoaded => _project != null;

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
        _name = newName;
        Save();
    }
    
    

    public static void Build(string path, params ILogger[] loggers)
    {
        Save();
        _project?.Build(loggers);
    }
}