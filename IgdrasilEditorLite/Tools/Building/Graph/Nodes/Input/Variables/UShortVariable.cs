using System.Text;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input.Variables;


[Node("Input/Variables", "UShort")]
public class UShortVariable : BuildNode
{
    
    [Port(PortType.Output), ShowInInspector]
    private ushort Value;
    
    public override void Execute() { }
    public override byte[] Serialize() => BitConverter.GetBytes(Value);
    public override void Deserialize(byte[] data) => Value = BitConverter.ToUInt16(data, 0);
}