namespace Bifrost.Examples.Benchmarks;

internal sealed class BenchmarkGroupDefinition
{
    public string? Name { get; set; }
    public string? Mesh { get; set; }
    public int Count { get; set; } = 1;
    public int Columns { get; set; }
    public float Scale { get; set; } = 1;
    public float? Spacing { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
}
