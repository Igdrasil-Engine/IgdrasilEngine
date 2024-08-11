using IgdrasilEngine.Editor.Attributes;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Game.Tilemap;

public class Tile
{
    [SerializableField] [EditInInspector] public readonly string TextureName;

    public Tile(string textureName)
    {
        TextureName = textureName;
    }
}