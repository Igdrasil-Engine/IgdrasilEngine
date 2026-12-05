using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

[Serializable]
public class ShaderPassDefinition
{
    [SerializableField] private readonly List<ShaderStageDefinition> _stages = [];
    [SerializableField] public string? Name { get; private set; }
    public IReadOnlyList<ShaderStageDefinition> Stages => _stages;
    /// <summary>Optional per-pass depth/stencil state and depth texture declaration.</summary>
    [SerializableField] public ShaderRenderState? RenderState { get; private set; }
    /// <summary>Optional scheduling, target and input metadata for automatic execution.</summary>
    [SerializableField] public ShaderPassExecution? Execution { get; private set; }

    private ShaderPassDefinition() {}

    public ShaderPassDefinition(string? name, IEnumerable<ShaderStageDefinition> stages)
        : this(name, stages, null)
    {
    }

    /// <summary>Creates stages with optional fixed depth/stencil state.</summary>
    /// <param name="name">Pass name.</param>
    /// <param name="stages">Shader stages.</param>
    /// <param name="renderState">State preserved by Rune text and asset bundles.</param>
    public ShaderPassDefinition(string? name, IEnumerable<ShaderStageDefinition> stages, ShaderRenderState? renderState)
        : this(name, stages, renderState, null) { }

    /// <summary>Creates shader stages with fixed state and automatic execution metadata.</summary>
    /// <param name="name">Unique pass name.</param>
    /// <param name="stages">Graphics stages.</param>
    /// <param name="renderState">Fixed pipeline requirements.</param>
    /// <param name="execution">Target and input bindings.</param>
    public ShaderPassDefinition(string? name, IEnumerable<ShaderStageDefinition> stages, ShaderRenderState? renderState, ShaderPassExecution? execution)
    {
        Name = name;
        _stages = stages.ToList();
        renderState?.Validate(); RenderState = renderState; Execution = execution;
    }

    public IReadOnlyList<ShaderScript> ToScripts() => _stages.Select(stage => stage.ToScript()).ToList();
}
