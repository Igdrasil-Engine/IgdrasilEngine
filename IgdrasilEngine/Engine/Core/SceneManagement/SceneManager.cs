using IgdrasilEngine.Engine.Core.IO;

namespace IgdrasilEngine.Engine.Core.SceneManagement;

public static class SceneManager
{
    internal static Scene? Current { get; private set; }
    private static Dictionary<string, Scene> _scenes = new();
    
    

    public static Scene GetScene(string name)
    {
        return _scenes[name];
    }
    public static void Load(string file, IFileFormat<Dictionary<string, Scene>> format)
    {
        _scenes = format.Load(file);
    }
    public static void Save(string file, IFileFormat<Dictionary<string, Scene>> format)
    {
        format.Save(file, _scenes);
    }

    public static void Add(string name, Scene scene)
    {
        _scenes.Add(name, scene);
    }
    
    public static bool Load(int id)
    {
        id++;
        if (_scenes.Values.Count < id) return false;
        using var enumerator = _scenes.Values.GetEnumerator();
        Scene? scene = null;
        while (id != 0 && enumerator.MoveNext())
        {
            scene = enumerator.Current;
            id--;
        }
        
        if (scene == null) return false;
        if (scene == Current) return false;
        Unload();
        Load(scene);
        return true;
    }
    public static bool Load(string name)
    {
        if (!_scenes.TryGetValue(name, out var scene)) return false;
        if (scene == Current) return false;
        Unload();
        Load(scene);
        Current = scene;
        return true;
    }
    private static void Load(Scene scene)
    {
        Current = scene;
        Current.Start();
    }
    private static void Unload()
    {
        if (Current == null) return;
        Current.End();
        Current = null;
    }
}