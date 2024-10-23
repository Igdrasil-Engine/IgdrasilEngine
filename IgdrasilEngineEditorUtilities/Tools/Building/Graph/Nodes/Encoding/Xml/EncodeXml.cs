using System.Xml.Linq;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Xml;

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