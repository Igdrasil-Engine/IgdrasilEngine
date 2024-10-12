namespace IgdrasilEditorLite.Tools.Building.Graph.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class PortAttribute(PortType type, string dataType, string? name = null) : Attribute
{
    public PortType Type { get; } = type;
    public string DataType { get; } = dataType;
    public string? Name { get; } = name;
}