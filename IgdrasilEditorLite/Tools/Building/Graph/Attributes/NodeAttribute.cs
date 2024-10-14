using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEditorLite.Tools.Building.Graph.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class NodeAttribute(string path = "", string? name = null) : Attribute
{
    public string? Name { get; } = name?.Replace("\\", "/"); 
    public string Path { get; } = path; 
    
}