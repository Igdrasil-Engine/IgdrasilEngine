using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tile
{
    [SerializableField] [EditInInspector] public readonly string TextureName;
    [SerializableField] [EditInInspector] public readonly Box2 UV;

    public Tile(string textureName, Box2 uv)
    {
        TextureName = textureName;
        UV = uv;
    }
    public Tile(string textureName)
    {
        TextureName = textureName;
        UV = new Box2(0, 0, 1, 1);
    }
}