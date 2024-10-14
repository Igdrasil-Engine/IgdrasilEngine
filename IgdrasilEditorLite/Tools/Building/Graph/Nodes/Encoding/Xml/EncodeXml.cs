using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Encoding.Xml;

[Node("Encoding/Xml", "Encode Xml")]
public class EncodeXml : BuildNode
{
    [Port(PortType.Input)]
    private XDocument Document;
    
    [ShowInInspector]
    private SaveOptions SaveOptions = SaveOptions.None;
    
    [Port(PortType.Output)]
    private string Result;

    public override void Execute()
    {
        using var sw = new StringWriter();
        Document.Save(sw, SaveOptions);
        Result = sw.ToString();
    }

    public override byte[] Serialize() => [(byte)SaveOptions];

    public override void Deserialize(byte[] data) => SaveOptions = (SaveOptions)data[0];
}