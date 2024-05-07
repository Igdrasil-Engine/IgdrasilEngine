using IgdrasilEngine.Engine.Core.IO;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.Core.Graphics;

public static class SpriteBuffer
{
    private static Dictionary<string, Sprite> _sprites = new();

    public static void Load(string file, IFileFormat<Dictionary<string, Sprite>> format)
    {
        _sprites = format.Load(file);
    }
    public static void Save(string file, IFileFormat<Dictionary<string, Sprite>> format) 
    {
        format.Save(file, _sprites);
    }
    
    public static void Add(string name, Sprite sprite)
    {
        _sprites.Add(name, sprite);
    }
    public static bool Has(string name)
    {
        return _sprites.ContainsKey(name);
    }
    public static Sprite Get(string name)
    {
        return _sprites[name];
    }
}