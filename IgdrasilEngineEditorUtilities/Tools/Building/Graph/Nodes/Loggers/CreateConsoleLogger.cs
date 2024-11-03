using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;
using Microsoft.Build.Framework;
using Microsoft.Build.Logging;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Loggers;

[Node("Loggers", "Console Logger")]
public class CreateConsoleLogger : BuildNode
{
    [ShowInInspector] 
    public LoggerVerbosity Verbosity = LoggerVerbosity.Normal;
    
    [Port(PortType.Output)] 
    public ILogger Logger;

    public override void Execute() => Logger = new ConsoleLogger(Verbosity);
    

    public override byte[] Serialize() => [(byte)Verbosity];

    public override void Deserialize(byte[] data) => Verbosity = (LoggerVerbosity)data[0];
}