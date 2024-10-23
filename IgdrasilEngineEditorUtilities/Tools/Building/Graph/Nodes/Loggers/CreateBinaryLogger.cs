using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;
using Microsoft.Build.Framework;
using Microsoft.Build.Logging;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Loggers;

[Node("Loggers", "Binary Logger")]
public class CreateBinaryLogger : BuildNode
{
    [ShowInInspector] 
    public LoggerVerbosity Verbosity = LoggerVerbosity.Normal;
    [ShowInInspector] 
    public BinaryLogger.ProjectImportsCollectionMode Mode = BinaryLogger.ProjectImportsCollectionMode.Embed;
    
    [Port(PortType.Output)] 
    public ILogger Logger;

    public override void Execute() => Logger = new BinaryLogger
    {
        Verbosity = Verbosity,
        CollectProjectImports = Mode
    };
    

    public override byte[] Serialize() => [(byte)Verbosity, (byte) Mode];

    public override void Deserialize(byte[] data)
    {
        Verbosity = (LoggerVerbosity)data[0];
        Mode = (BinaryLogger.ProjectImportsCollectionMode)data[1];
    }
}