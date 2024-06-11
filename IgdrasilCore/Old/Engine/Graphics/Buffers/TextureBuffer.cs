using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Buffers;

public static class TextureBuffer
{
    private static Dictionary<string, Texture> _textures = new();
    
    public static void Load(string file, IFileFormat<Dictionary<string, Texture>> format)
    {
        _textures = format.Load(file);
    }
    public static void Append(string file, IFileFormat<Dictionary<string, Texture>> format)
    {
        foreach (var (key, value) in format.Load(file))
            _textures.Add(key, value);
    }
    public static void Save(string file, IFileFormat<Dictionary<string, Texture>> format) 
    {
        format.Save(file, _textures);
    }
    
    public static void Add(string name, Texture texture)
    {
        _textures.Add(name, texture);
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