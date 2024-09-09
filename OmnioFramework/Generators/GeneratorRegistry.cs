namespace OmnioFramework.Generators;

public static class GeneratorRegistry
{
    private static readonly Dictionary<GeneratorType, Dictionary<string, ILevelGenerator>> Generators = new();
    public static void Registrate(string name, ILevelGenerator generator, GeneratorType type)
    {
        if (!Generators.ContainsKey(type))
            Generators[type] = new Dictionary<string, ILevelGenerator>();
        Generators[type][name] = generator;
    }

    public static IReadOnlyDictionary<string, ILevelGenerator> GetGenerators(GeneratorType type)
    {
        return Generators[type];
    }
}