using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "ULong")]
public class ULongVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private ulong Value;
    
    public override void Execute() { }
    public override byte[] Serialize() => BitConverter.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = BitConverter.ToUInt64(data, 0);
}