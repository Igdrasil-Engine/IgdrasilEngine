namespace IgdrasilEngine.Engine.Graphics.Structures.Shaders;

public interface IShaderDefinitionSource
{
    string? Name { get; }
    IReadOnlyList<ShaderPropertyDefinition> Properties { get; }
    IReadOnlyList<ShaderBindingDefinition> Bindings { get; }
    IReadOnlyList<ShaderPassDefinition> Passes { get; }
    IReadOnlyList<ShaderScript> Scripts { get; }
}
