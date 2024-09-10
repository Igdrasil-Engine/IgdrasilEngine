namespace OmnioFramework.Generators;

public static class CellMapGeneratorRegistry
{
    private static readonly Dictionary<GeneratorType, Dictionary<string, ICellMapGenerator>> Generators = new();
    public static void Registrate(string name, ICellMapGenerator generator, GeneratorType type)
    {
        if (!Generators.ContainsKey(type))
            Generators[type] = new Dictionary<string, ICellMapGenerator>();
        Generators[type][name] = generator;
    }

    public static IReadOnlyDictionary<string, ICellMapGenerator> GetGenerators(GeneratorType type)
    {
        return Generators[type];
    }
}