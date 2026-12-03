namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

public interface IShaderDefinitionSource
{
    string? Name { get; }
    IReadOnlyList<ShaderPropertyDefinition> Properties { get; }
    IReadOnlyList<ShaderBindingDefinition> Bindings { get; }
    IReadOnlyList<ShaderPassDefinition> Passes { get; }
    /// <summary>Optional named targets for automatic multi-pass execution.</summary>
    IReadOnlyList<ShaderRenderTargetDefinition> RenderTargets => [];
    IReadOnlyList<ShaderScript> Scripts { get; }
}
