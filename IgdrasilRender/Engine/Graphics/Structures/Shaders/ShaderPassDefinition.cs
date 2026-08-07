using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Graphics.Structures.Shaders;

[Serializable]
public class ShaderPassDefinition
{
    [SerializableField] private readonly List<ShaderStageDefinition> _stages = [];
    [SerializableField] public string? Name { get; private set; }
    public IReadOnlyList<ShaderStageDefinition> Stages => _stages;

    private ShaderPassDefinition() {}

    public ShaderPassDefinition(string? name, IEnumerable<ShaderStageDefinition> stages)
    {
        Name = name;
        _stages = stages.ToList();
    }

    public IReadOnlyList<ShaderScript> ToScripts() => _stages.Select(stage => stage.ToScript()).ToList();
}
