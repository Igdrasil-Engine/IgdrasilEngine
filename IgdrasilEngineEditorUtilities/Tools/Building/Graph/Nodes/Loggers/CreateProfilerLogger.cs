using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;
using Microsoft.Build.Framework;
using Microsoft.Build.Logging;

namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Nodes.Loggers;

[Node("Loggers", "Profiler Logger")]
public class CreateProfilerLogger : BuildNode
{
    [Port(PortType.Input), ShowInInspector] 
    public string File = "";
    [ShowInInspector] 
    public LoggerVerbosity Verbosity = LoggerVerbosity.Normal;
    
    [Port(PortType.Output)] 
    public ILogger Logger;

    public override void Execute() => Logger = new ProfilerLogger(File) { Verbosity = Verbosity };
    

    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(File);
        writer.Write((int) Verbosity);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        File = reader.ReadString();
        Verbosity = (LoggerVerbosity)reader.ReadInt32();
    }
}