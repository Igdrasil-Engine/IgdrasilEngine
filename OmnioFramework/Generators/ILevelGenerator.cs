using IgdrasilEngine.Engine.Math.Vectors;
using OmnioFramework.Map;

namespace OmnioFramework.Generators;

public interface ILevelGenerator
{
    public void Generate(IMap map, long seed);
}