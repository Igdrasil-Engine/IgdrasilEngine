using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Logic;

[Node("Math", "Bitwise Xor")]
public class BitwiseXor : BuildNode
{ 
    [Port(PortType.Input)]
    private dynamic A;
    [Port(PortType.Input)]
    private dynamic B;
    
    [Port(PortType.Output)]
    private dynamic Result;
    public override void Execute()
    {
        Result = A ^ B;
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}