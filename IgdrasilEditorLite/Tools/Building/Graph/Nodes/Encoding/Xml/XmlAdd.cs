using System.Xml.Linq;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Xml Add")]
public class XmlAdd : BuildNode
{
    [Port(PortType.Input, "Node")]
    private XContainer Input;
    [Port(PortType.Input)]
    private object? Content;
    
    public override void Execute() => Input.Add(Content);

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}