using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Equality;

[Node("Equality", "Less Or Equal Than")]
public class LessEqualThan : BuildNode
{ 
    [Port(PortType.Input)]
    private dynamic A;
    [Port(PortType.Input)]
    private dynamic B;
    
    [Port(PortType.Output)]
    private bool Result;
    public override void Execute()
    {
        Result = A <= B;
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}