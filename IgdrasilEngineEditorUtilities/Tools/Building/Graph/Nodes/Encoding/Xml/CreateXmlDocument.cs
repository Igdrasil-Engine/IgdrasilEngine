using System.Xml.Linq;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Xml Document")]
public class CreateXmlDocument : BuildNode
{
    [Port(PortType.Output)]
    private XDocument Node;

    public override void Execute() => Node = new XDocument();
    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}