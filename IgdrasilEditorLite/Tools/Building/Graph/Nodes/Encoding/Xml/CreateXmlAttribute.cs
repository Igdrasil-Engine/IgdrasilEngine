using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Xml Attribute")]
public class CreateXmlAttribute : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private string Name;
    
    [Port(PortType.Input)]
    private object Value;
    
    [Port(PortType.Output)]
    private XAttribute Node;

    public override void Execute() => Node = new XAttribute(Name, Value);
    public override byte[] Serialize() => 
        System.Text.Encoding.UTF8.GetBytes(Name);
    public override void Deserialize(byte[] data) => 
        Name = System.Text.Encoding.UTF8.GetString(data);
}