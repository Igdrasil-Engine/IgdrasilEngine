using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "UInt")]
public class UIntVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private uint Value;
    
    public override void Execute() { }
    public override byte[] Serialize() => BitConverter.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = BitConverter.ToUInt32(data, 0);
}