using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tile
{
    [SerializableField] [EditInInspector] public readonly Texture Texture;

    public Tile(Texture texture)
    {
        Texture = texture;
    }
}