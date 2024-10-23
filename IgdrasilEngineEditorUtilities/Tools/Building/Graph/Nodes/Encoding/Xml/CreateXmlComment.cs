using System.Xml.Linq;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Xml;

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