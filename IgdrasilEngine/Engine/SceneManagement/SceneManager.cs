
using IgdrasilEngine.Engine.IO.AssetBundle;

namespace IgdrasilEngine.Engine.SceneManagement;

public static class SceneManager
{
    public static Scene? Current { get; private set; }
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
        if (Scenes.Values.Count < id) return false;
        using var enumerator = Scenes.Values.GetEnumerator();
        Scene? scene = null;
        while (id != 0 && enumerator.MoveNext())
        {
            scene = enumerator.Current;
            id--;
        }
        
        if (scene == null) return false;
        if (Equals(scene, Current)) return false;
        Load(scene);
        return true;
    }
    public static bool LoadCopy(int id)
    {
        id++;
        if (Scenes.Values.Count < id) return false;
        Scene? scene = null;
        foreach (var scenesValue in Scenes.Values)
        {
            scene = scenesValue;
            id--;
            if (id == 0) break;
        }
        
        if (scene == null) return false;
        if (Equals(scene, Current)) return false;
        LoadCopy(scene);
        return true;
    }
    public static bool Load(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene)) return false;
        if (Equals(scene, Current)) return false;
        Load(scene);
        return true;
    }
    public static bool LoadCopy(string name)
    {
        if (!Scenes.TryGetValue(name, out var scene)) return false;
        if (Equals(scene, Current)) return false;
        LoadCopy(scene);
        return true;
    }
    private static void Load(Scene scene)
    {
        Unload();
        Current = scene;
        Physics.Physics.Load(Current);
        Current.Start();
    }
    private static void LoadCopy(Scene scene)
    {
        Unload();
        
        CopyBuffer.Serialize(scene);
        Current = (Scene) CopyBuffer.Deserialize(scene.GUID);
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
    }

    public static void Clear()
    {
        Unload();
        Scenes.Clear();
    }
}