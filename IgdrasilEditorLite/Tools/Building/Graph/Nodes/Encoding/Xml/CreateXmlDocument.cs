using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Xml Document")]
public class CreateXmlDocument : BuildNode
{
    [Port(PortType.Output)]
    private XDocument Node;

    public override void Execute() => Node = new XDocument();
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}