using OmnioFramework.Map;

namespace OmnioFramework.Generators;

public interface ICellMapGenerator
{
    public void Generate(CellMap map, GeneratorProperties properties);
}