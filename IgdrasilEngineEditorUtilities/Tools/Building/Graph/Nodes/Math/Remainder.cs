using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Math;

[Node("Math")]
public class Remainder : BuildNode
{ 
    [Port(PortType.Input)]
    private dynamic A;
    [Port(PortType.Input)]
    private dynamic B;
    
    [Port(PortType.Output)]
    private dynamic Result;
    public override void Execute()
    {
        Result = A % B;
    }

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}