using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Logic;

[Node("Logic")]
public class Not : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    private bool A;
    
    [Port(PortType.Output)]
    private bool Result;
    public override void Execute()
    {
        Result = !A;
    }

    public override byte[] Serialize() => [(byte)(A ? 1 : 0)];

    public override void Deserialize(byte[] data) => A = data[0] != 0;
}