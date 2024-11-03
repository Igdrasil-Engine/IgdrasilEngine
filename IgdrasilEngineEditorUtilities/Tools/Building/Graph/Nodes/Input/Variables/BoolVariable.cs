using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "Boolean")]
public class BoolVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private bool Value;
    
    public override void Execute() { }
    public override byte[] Serialize() => BitConverter.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = BitConverter.ToBoolean(data, 0);
}