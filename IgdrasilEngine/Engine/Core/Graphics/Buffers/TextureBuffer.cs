using IgdrasilEngine.Engine.IO;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics;

public static class TextureBuffer
{
    private static Dictionary<string, Texture> _textures = new();
    
    public static void Load(string file, IFileFormat<Dictionary<string, Texture>> format)
    {
        _textures = format.Load(file);
    }
    public static void Save(string file, IFileFormat<Dictionary<string, Texture>> format) 
    {
        format.Save(file, _textures);
    }
    
    public static void Add(string name, string filepath)
    {
        _textures.Add(name, new Texture(filepath));
    }
    public static void Add(string name, string filepath, Box2i rect)
    {
        _textures.Add(name, new Texture(filepath, rect));
    }
    public static void Add(string name, string filepath, Box2 rect)
    {
        _textures.Add(name, new Texture(filepath, rect));
    }
    public static bool Has(string name)
    {
        return _textures.ContainsKey(name);
    }
    public static Texture Get(string name)
    {
        return _textures[name];
    }
}