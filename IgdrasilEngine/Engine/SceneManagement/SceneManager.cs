
using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Engine.SceneManagement;

public static class SceneManager
{
    public static Scene? Current { get; private set; }
    public static string? CurrentName { get; private set; }
    private static readonly Dictionary<string, Scene> Scenes = new();
    private static readonly AssetBundle CopyBuffer = [];
    
    public static Scene GetScene(string name)
    {
        return Scenes[name];
    }

    public static void Add(string name, Scene scene)
    {
        Scenes.Add(name, scene);
    }
    public static bool Replace(string name, Scene scene)
    {
        if (!Scenes.ContainsKey(name)) return false;
        Scenes[name] = scene;
        return true;
    }
    
    public static bool Load(int id)
    {
        id++;
        if (Scenes.Count < id) return false;
        Scene? scene = null;
        string? name = null;
        foreach (var pair in Scenes)
        {
            name = pair.Key;
            scene = pair.Value;
            id--;
            if (id == 0) break;
        }
        
        if (scene == null || name == null) return false;
        if (Equals(scene, Current)) return false;
        Load(scene, name);
        return true;
    }
    public static bool LoadCopy(int id)
    {
        id++;
        if (Scenes.Count < id) return false;
        Scene? scene = null;
        string? name = null;
        foreach (var pair in Scenes)
        {
            name = pair.Key;
            scene = pair.Value;
            id--;
            if (id == 0) break;
        }
        
        if (scene == null) return false;
        if (Equals(scene, Current)) return false;
        LoadCopy(scene, name);
        return true;
    }
    public static bool Load(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene)) return false;
        if (Equals(scene, Current)) return false;
        Load(scene, name);
        return true;
    }
    public static bool LoadCopy(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene)) return false;
        if (Equals(scene, Current)) return false;
        LoadCopy(scene, name);
        return true;
    }
    private static void Load(Scene scene, string name)
    {
        Unload();
        Current = scene;
        CurrentName = name;
        Physics.Physics.Load(Current);
        Current.Start();
    }
    private static void LoadCopy(Scene scene, string name)
    {
        Unload();
        
        CopyBuffer.Serialize(scene);
        Current = (Scene) CopyBuffer.Deserialize(scene.GUID);
        CurrentName = name;
        CopyBuffer.Clear();
        
        Physics.Physics.Load(Current);
        Current.Start();
    }
    public static void Unload()
    {
        if (Current == null) return;
        Current.End();
        Physics.Physics.Unload();
        Current = null;
        CurrentName = null;
    }

    public static void Clear()
    {
        Unload();
        Scenes.Clear();
    }
}