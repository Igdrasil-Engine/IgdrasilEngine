using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bifrost.Examples.Benchmarks;

internal sealed class BenchmarkSceneDefinition
{
    public string Name { get; set; } = "Mixed scene";
    public float GroupGap { get; set; } = 1;
    public bool AutoFit { get; set; } = true;
    public float FitMargin { get; set; } = 1.1f;
    public float? CameraDistance { get; set; }
    public bool Static { get; set; }
    public BenchmarkGroupDefinition[] Groups { get; set; } = [];

    internal static BenchmarkSceneDefinition Parse(string json) =>
        JsonSerializer.Deserialize<BenchmarkSceneDefinition>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new FormatException("Scene definition cannot be null.");
}
