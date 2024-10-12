using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "String")]
public class StringNode : IBuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    public string Value = "";
    
    public override void Execute() { }
    public override byte[] Serialize() => Encoding.UTF8.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = Encoding.UTF8.GetString(data);
}