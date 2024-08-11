namespace OmnioFramework.Generators;

public static class GeneratorRegistry
{
    private static Dictionary<GeneratorType, Dictionary<string, ILevelGenerator>> _generators = new();
    public static void Registrate(string name, ILevelGenerator generator, GeneratorType type)
    {
        if (!_generators.ContainsKey(type))
            _generators[type] = new Dictionary<string, ILevelGenerator>();
        _generators[type][name] = generator;
    }
}