using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tile
{
    [SerializableField] [EditInInspector] public readonly string TextureName;

    public Tile(string textureName)
    {
        TextureName = textureName;
    }
}