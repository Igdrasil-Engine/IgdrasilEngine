using System.IO;
using IgdrasilAuto.Editor.Tools.Packing;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO.AssetBundle;
using Microsoft.Build.Framework;
using YamlDotNet.Core.Events;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Operations;

[Node("Operations", "Pack Assets")]
public class PackAssets : BuildNode
{
    [Port(PortType.Input), ShowInInspector]
    public string Directory;
    [Port(PortType.Input), ShowInInspector]
    public bool CompileShaders;
    [Port(PortType.Input), ShowInInspector]
    public bool PackCode;
    
    [Port(PortType.Input)]
    public IAssetBundleSerializer Serializer;
    
    public override void Execute()
    {
        var compileShaders = AssetPacker.CompileShaders;
        var packCode = AssetPacker.PackCode;
        
        AssetPacker.CompileShaders = CompileShaders;
        AssetPacker.PackCode = PackCode;
        AssetPacker.PackAssets(Directory, Serializer);
        
        AssetPacker.CompileShaders = compileShaders;
        AssetPacker.PackCode = packCode;
    }

    public override byte[] Serialize()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Directory);
        writer.Write(CompileShaders);
        writer.Write(PackCode);
        return stream.ToArray();
    }

    public override void Deserialize(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        Directory = reader.ReadString();
        CompileShaders = reader.ReadBoolean();
        PackCode = reader.ReadBoolean();
    }
}