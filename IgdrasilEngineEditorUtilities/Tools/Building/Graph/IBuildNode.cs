using IgdrasilEngine.Editor.IO.Serializables;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph;

public abstract class BuildNode : IBinarySerializable
{
    [Port(PortType.Input, "Can Execute")] 
    public bool CanExecute = true;
    
    [Port(PortType.Output, "Is Completed")] 
    public bool IsCompleted = false;
    
    public Guid Id { get; internal set; } = Guid.NewGuid();
    public Vector2 Position { get; set; }
    public abstract void Execute();
    public abstract byte[] Serialize();
    public abstract void Deserialize(byte[] data);
}