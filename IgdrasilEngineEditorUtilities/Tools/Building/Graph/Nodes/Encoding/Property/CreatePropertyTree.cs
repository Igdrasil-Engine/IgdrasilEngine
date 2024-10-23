using IgdrasilEngine.Engine.IO;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Encoding.Property;

[Node("Encoding/Property", "Create Property Tree")]
public class CreatePropertyTree : BuildNode
{
    [Port(PortType.Output)]
    private PropertiesUtils.PropertyTree PropertyTree;

    public override void Execute()
    {
        PropertyTree = new PropertiesUtils.PropertyTree();
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}