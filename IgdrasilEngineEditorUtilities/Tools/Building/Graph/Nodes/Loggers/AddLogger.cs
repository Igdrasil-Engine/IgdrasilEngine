using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;
using Microsoft.Build.Framework;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Loggers;

[Node("Loggers", "Add Logger")]
public class AddLogger : BuildNode
{
    [Port(PortType.Input, "Loggers")] 
    public List<ILogger> Input = [];
    
    [Port(PortType.Input)] 
    public ILogger Logger;
    
    [Port(PortType.Output, "Loggers")] 
    public List<ILogger> Output => Input;

    public override void Execute() => Input.Add(Logger);


    public override byte[] Serialize() => [];

    public override void Deserialize(byte[] data) {}
}