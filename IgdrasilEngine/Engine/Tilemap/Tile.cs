using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tile
{
    [SerializableField] [EditInInspector] public readonly string Texture;

    public Tile(string texture)
    {
        Texture = texture;
    }
}