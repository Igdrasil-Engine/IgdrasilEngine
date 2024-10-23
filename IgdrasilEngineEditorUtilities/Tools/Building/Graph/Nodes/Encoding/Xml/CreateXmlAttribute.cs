using System.Xml.Linq;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Xml;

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