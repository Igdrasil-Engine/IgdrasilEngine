using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "Byte")]
public class ByteVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private byte Value;
    
    public override void Execute() { }
    public override byte[] Serialize() => [Value];
    public override void Deserialize(byte[] data) => Value = data[0];
}