using IgdrasilEngine.Editor.IO.Serializables;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEditorLite.Tools.Building.Graph;

public abstract class IBuildNode : IBinarySerializable
{
    public Guid Id { get; internal set; } = Guid.NewGuid();
    public Vector2 Position { get; set; }
    public abstract void Execute();
    public abstract byte[] Serialize();
    public abstract void Deserialize(byte[] data);
}