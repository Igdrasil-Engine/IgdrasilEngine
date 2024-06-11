using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Font;
using IgdrasilEngine.Engine.IO;

namespace IgdrasilEngine.Engine.Graphics.Buffers;

public static class FontBuffer
{
    private static Dictionary<string, MeshFont> _fonts = new();
    
    public static void Load(string file, IFileFormat<Dictionary<string, MeshFont>> format)
    {
        _fonts = format.Load(file);
    }
    public static void Save(string file, IFileFormat<Dictionary<string, MeshFont>> format) 
    {
        format.Save(file, _fonts);
    }
    
    public static void Add(string name, byte[] data)
    {
        _fonts.Add(name, new MeshFont(data));
    }
    public static bool Has(string name)
    {
        return _fonts.ContainsKey(name);
    }
    public static MeshFont Get(string name)
    {
        return _fonts[name];
    }
}