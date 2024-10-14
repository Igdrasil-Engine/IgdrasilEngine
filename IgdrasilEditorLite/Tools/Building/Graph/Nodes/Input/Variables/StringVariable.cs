using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "String")]
public class StringVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private string Value = "";
    
    public override void Execute() { }
    public override byte[] Serialize() => System.Text.Encoding.UTF8.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = System.Text.Encoding.UTF8.GetString(data);
}