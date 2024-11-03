namespace IgdrasilEngineEditorUtilities.Tools.Building.Graph.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class PortAttribute(PortType type, string? name = null) : Attribute
{
    public PortType Type { get; } = type;
    public string? Name { get; } = name;
}