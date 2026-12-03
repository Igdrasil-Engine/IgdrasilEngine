using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>Serializable Vulkan shader asset whose passes contain compiled stages rather than source text.</summary>
public sealed class SpirVShaderDefinition : IShaderDefinitionSource
{
    [SerializableField] private readonly List<ShaderPropertyDefinition> _properties = [];
    [SerializableField] private readonly List<ShaderBindingDefinition> _bindings = [];
    [SerializableField] private readonly List<ShaderPassDefinition> _passes = [];
    [SerializableField] private readonly List<ShaderRenderTargetDefinition> _renderTargets = [];

    private SpirVShaderDefinition() { }

    /// <summary>Creates a compiled definition preserving the shader's pass and binding metadata.</summary>
    /// <param name="name">Asset name.</param>
    /// <param name="properties">Declared properties.</param>
    /// <param name="bindings">Declared bindings.</param>
    /// <param name="passes">Passes containing SPIR-V stages.</param>
    public SpirVShaderDefinition(string? name, IEnumerable<ShaderPropertyDefinition> properties,
        IEnumerable<ShaderBindingDefinition> bindings, IEnumerable<ShaderPassDefinition> passes)
        : this(name,properties,bindings,passes,[]) { }

    /// <summary>Creates a compiled shader preserving automatic render target/pass metadata.</summary>
    /// <param name="name">Shader name.</param>
    /// <param name="properties">Properties.</param>
    /// <param name="bindings">Bindings.</param>
    /// <param name="passes">Compiled passes.</param>
    /// <param name="renderTargets">Named targets.</param>
    public SpirVShaderDefinition(string? name, IEnumerable<ShaderPropertyDefinition> properties,
        IEnumerable<ShaderBindingDefinition> bindings, IEnumerable<ShaderPassDefinition> passes, IEnumerable<ShaderRenderTargetDefinition> renderTargets)
    {
        Name = name;
        _properties = properties.ToList();
        _bindings = bindings.ToList();
        _passes = passes.ToList();
        _renderTargets = renderTargets.ToList();
    }

    /// <inheritdoc />
    [SerializableField] public string? Name { get; private set; }
    /// <inheritdoc />
    public IReadOnlyList<ShaderPropertyDefinition> Properties => _properties;
    /// <inheritdoc />
    public IReadOnlyList<ShaderBindingDefinition> Bindings => _bindings;
    /// <inheritdoc />
    public IReadOnlyList<ShaderPassDefinition> Passes => _passes;
    /// <inheritdoc />
    public IReadOnlyList<ShaderRenderTargetDefinition> RenderTargets => _renderTargets.AsReadOnly();
    /// <summary>Compiled assets do not retain source scripts.</summary>
    public IReadOnlyList<ShaderScript> Scripts => [];
}
