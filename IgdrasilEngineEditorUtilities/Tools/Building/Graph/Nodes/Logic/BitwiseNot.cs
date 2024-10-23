using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Logic;

[Node("Math", "Bitwise Not")]
public class BitwiseNot : BuildNode
{ 
    [Port(PortType.Input)]
    private dynamic A;
    
    [Port(PortType.Output)]
    private dynamic Result;
    public override void Execute()
    {
        Result = ~A;
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}