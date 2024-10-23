using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "Float")]
public class FloatVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private float Value;
    
    public override void Execute() { }
    public override byte[] Serialize() => BitConverter.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = BitConverter.ToSingle(data, 0);
}