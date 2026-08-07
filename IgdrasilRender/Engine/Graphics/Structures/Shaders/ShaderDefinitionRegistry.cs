namespace IgdrasilEngine.Engine.Graphics.Structures.Shaders;

public static class ShaderDefinitionRegistry
{
    private static readonly Dictionary<string, IShaderDefinitionSource> Definitions = new(StringComparer.OrdinalIgnoreCase);

    public static void Register(IShaderDefinitionSource definition)
    {
        if (string.IsNullOrWhiteSpace(definition.Name)) return;
        Definitions[definition.Name] = definition;
    }

    public static bool TryGet(string name, out IShaderDefinitionSource? definition) =>
        Definitions.TryGetValue(name, out definition);

    public static void Clear() => Definitions.Clear();
}
