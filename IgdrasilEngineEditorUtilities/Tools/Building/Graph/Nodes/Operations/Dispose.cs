using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Operations;

[Node("Operations")]
public class Dispose : BuildNode
{
    
    [Port(PortType.Input)]
    private IDisposable Disposable;
    public override void Execute() => Disposable.Dispose();
    

    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) { }
}