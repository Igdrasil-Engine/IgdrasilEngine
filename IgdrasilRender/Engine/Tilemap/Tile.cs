using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Boxes;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tile
{
    [SerializableField] [ShowInInspector] public readonly string TextureName;
    [SerializableField] [ShowInInspector] public readonly FBox2 UV;

    public Tile(string textureName, FBox2 uv)
    {
        TextureName = textureName;
        UV = uv;
    }
    public Tile(string textureName)
    {
        TextureName = textureName;
        UV = new FBox2(0, 0, 1, 1);
    }

    public virtual int MaterialId() => 0;
}