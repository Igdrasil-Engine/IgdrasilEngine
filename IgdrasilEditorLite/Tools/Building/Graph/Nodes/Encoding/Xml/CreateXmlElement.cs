using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Xml Element")]
public class CreateXmlElement : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Name;
    
    [Port(PortType.Output)]
    private XElement Node;

    public override void Execute() => Node = new XElement(Name);
    public override byte[] Serialize() => 
        System.Text.Encoding.UTF8.GetBytes(Name);
    public override void Deserialize(byte[] data) => 
        Name = System.Text.Encoding.UTF8.GetString(data);
}