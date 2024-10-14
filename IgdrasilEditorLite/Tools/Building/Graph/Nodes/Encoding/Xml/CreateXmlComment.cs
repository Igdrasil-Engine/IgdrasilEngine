using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Xml Comment")]
public class CreateXmlComment : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Comment;
    
    [Port(PortType.Output)]
    private XComment Node;

    public override void Execute() => Node = new XComment(Comment);
    public override byte[] Serialize() => 
        System.Text.Encoding.UTF8.GetBytes(Comment);
    public override void Deserialize(byte[] data) => 
        Comment = System.Text.Encoding.UTF8.GetString(data);
}