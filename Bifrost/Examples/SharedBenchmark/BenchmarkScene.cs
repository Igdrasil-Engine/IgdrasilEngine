using System.Diagnostics;
using System.Globalization;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace Bifrost.Examples.Benchmarks;

internal sealed class BenchmarkScene
{
    internal IReadOnlyList<BenchmarkGroup> Groups { get; }
    internal IReadOnlyList<BenchmarkMesh> Meshes { get; }
    internal int Objects => Groups.Sum(group => group.Count);
    internal long TrianglesPerFrame => Groups.Sum(group => (long)group.Mesh.Indices.Length / 3 * group.Count);
    internal bool Static { get; }
    internal string Name { get; }
    internal FMatrix4x4 View { get; private set; } = FMatrix4x4.Identity;
    internal float FarPlane { get; private set; } = 100;
    internal float CameraDistance { get; private set; } = 5;
    internal FVector3 CameraTarget { get; private set; }
    internal FVector3 BoundsMin { get; private set; }
    internal FVector3 BoundsMax { get; private set; }
    private readonly Dictionary<string, BenchmarkMesh> _meshes = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<BenchmarkMesh, float> _radii = [];

    internal BenchmarkScene(string[] args)
    {
        var scenePath = Value(args, "--scene");
        var meshPath = Value(args, "--mesh");
        var objects = Value(args, "--objects");
        var multiplier = Value(args, "--scene-multiplier");
        if (scenePath is not null && (meshPath is not null || objects is not null))
            throw new ArgumentException("--scene cannot be combined with --mesh or --objects; edit group counts or use --scene-multiplier.");
        if (scenePath is null && multiplier is not null) throw new ArgumentException("--scene-multiplier requires --scene.");
        var load = Stopwatch.StartNew();
        if (scenePath is null)
        {
            var count = objects is null ? 1 : int.Parse(objects, CultureInfo.InvariantCulture);
            CheckCount(count);
            var mesh = LoadMesh(meshPath, Environment.CurrentDirectory);
            Name = meshPath is null ? "Cube" : Path.GetFileName(meshPath);
            Static = args.Contains("--static");
            var columns = (int)Math.Ceiling(Math.Sqrt(count));
            var rows = (count + columns - 1) / columns;
            var positions = new FVector3[count];
            if (count > 1)
                for (var i = 0; i < count; i++)
                    positions[i] = new((i % columns - (columns - 1) * 0.5f) * 2.7f / columns,
                        ((rows - 1) * 0.5f - i / columns) * 2.7f / columns, 0);
            Groups = [new(Name, mesh, positions, count == 1 ? 1 : 0.85f / columns)];
            var view = View;
            FMatrix4x4.Translate(ref view, new FVector3(0, 0, -5));
            View = view;
        }
        else
        {
            var definition = BenchmarkSceneDefinition.Parse(File.ReadAllText(scenePath));
            var factor = multiplier is null ? 1 : int.Parse(multiplier, CultureInfo.InvariantCulture);
            Name = factor == 1 ? definition.Name : $"{definition.Name} ×{factor}";
            Static = args.Contains("--static") || definition.Static;
            Groups = Arrange(definition, Path.GetDirectoryName(Path.GetFullPath(scenePath))!, factor);
        }
        Meshes = _meshes.Values.ToArray();
        Console.WriteLine($"Scene: {Name}; {Groups.Count} groups; {Meshes.Count} unique GPU meshes; {Objects} objects/draws; {TrianglesPerFrame} submitted triangles/frame; {(Static ? "fixed pose" : "rotating")}; load {load.Elapsed.TotalSeconds:F2} s (excluded).");
        foreach (var group in Groups)
            Console.WriteLine($"  Group {group.Name}: {group.Mesh.Vertices.Length} vertices; {group.Mesh.Indices.Length / 3} triangles/mesh; {group.Count} objects; scale {group.Scale.ToString(CultureInfo.InvariantCulture)}.");
        Console.WriteLine(FormattableString.Invariant($"Camera: distance {CameraDistance:F3}; far {FarPlane:F3}; target ({CameraTarget.X:F3}, {CameraTarget.Y:F3}, {CameraTarget.Z:F3})."));
    }

    private IReadOnlyList<BenchmarkGroup> Arrange(BenchmarkSceneDefinition definition, string directory, int multiplier)
    {
        if (multiplier is < 1 or > 10000) throw new ArgumentOutOfRangeException(nameof(multiplier), "Scene multiplier must be in 1..10000.");
        if (definition.Groups is null || definition.Groups.Length is < 1 or > 64)
            throw new FormatException("Scene must contain 1..64 groups.");
        if (!float.IsFinite(definition.GroupGap) || definition.GroupGap < 0 ||
            !float.IsFinite(definition.FitMargin) || definition.FitMargin < 1 ||
            (definition.CameraDistance is { } d && (!float.IsFinite(d) || d <= 0)))
            throw new FormatException("Scene requires nonnegative finite groupGap, fitMargin >= 1 and positive finite cameraDistance.");
        long total = 0;
        foreach (var group in definition.Groups)
        {
            if (group is null || group.Count is < 0 or > 10000 || group.Columns < 0 || group.Columns > 10000 ||
                !float.IsFinite(group.Scale) || group.Scale <= 0 || !float.IsFinite(group.X) || !float.IsFinite(group.Y) || !float.IsFinite(group.Z) ||
                (group.Spacing is { } spacing && (!float.IsFinite(spacing) || spacing <= 0)))
                throw new FormatException("Groups require nonnegative count, 0..10000 columns, finite offsets and positive finite scale/spacing.");
            total += (long)group.Count * multiplier;
        }
        CheckCount(total);
        var groups = new List<BenchmarkGroup>();
        var bottom = 0f;
        var boundsMin = new FVector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        var boundsMax = new FVector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
        foreach (var group in definition.Groups)
        {
            if (group.Count == 0) continue;
            var mesh = LoadMesh(group.Mesh, directory);
            var count = checked(group.Count * multiplier);
            var columns = group.Columns == 0 ? (int)Math.Ceiling(Math.Sqrt(count)) : Math.Min(count, group.Columns);
            var rows = (count + columns - 1) / columns;
            var step = group.Spacing ?? 4 * group.Scale;
            var radius = Radius(mesh) * group.Scale;
            var halfHeight = (rows - 1) * 0.5f * step + radius;
            var centerY = (groups.Count == 0 ? 0 : bottom - definition.GroupGap - halfHeight) + group.Y;
            bottom = centerY - halfHeight;
            var positions = new FVector3[count];
            for (var i = 0; i < count; i++)
            {
                var x = (i % columns - (columns - 1) * 0.5f) * step + group.X;
                var y = ((rows - 1) * 0.5f - i / columns) * step + centerY;
                positions[i] = new(x, y, group.Z);
                boundsMin = new(MathF.Min(boundsMin.X, x - radius), MathF.Min(boundsMin.Y, y - radius), MathF.Min(boundsMin.Z, group.Z - radius));
                boundsMax = new(MathF.Max(boundsMax.X, x + radius), MathF.Max(boundsMax.Y, y + radius), MathF.Max(boundsMax.Z, group.Z + radius));
            }
            groups.Add(new(group.Name ?? (group.Mesh is null ? "Cube" : Path.GetFileName(group.Mesh)), mesh, positions, group.Scale));
        }
        BoundsMin = boundsMin; BoundsMax = boundsMax;
        FitCamera(definition);
        return groups;
    }

    private void FitCamera(BenchmarkSceneDefinition definition)
    {
        CameraTarget = BoundsMin * 0.5f + BoundsMax * 0.5f;
        var half = (BoundsMax - BoundsMin) * 0.5f;
        // Both examples use a 960x640 window and a 50 degree vertical FOV.
        var projectionDistance = MathF.Max(half.Y, half.X / 1.5f) / MathF.Tan(50 * MathF.PI / 360);
        var distance = definition.CameraDistance ?? (definition.AutoFit ? half.Z + projectionDistance * definition.FitMargin + 0.1f : 5);
        if (!float.IsFinite(half.X) || !float.IsFinite(half.Y) || !float.IsFinite(half.Z) ||
            !float.IsFinite(distance) || !float.IsFinite(CameraTarget.X) || !float.IsFinite(CameraTarget.Y) ||
            !float.IsFinite(CameraTarget.Z) || distance <= half.Z + 0.1f)
            throw new FormatException("Scene bounds or camera distance are invalid; increase cameraDistance or reduce layout scale/offsets.");
        CameraDistance = distance;
        FarPlane = MathF.Max(100, distance + half.Z + 10);
        if (!float.IsFinite(FarPlane)) throw new FormatException("Scene bounds exceed the camera range.");
        var view = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref view, new FVector3(-CameraTarget.X, -CameraTarget.Y, -CameraTarget.Z - distance));
        View = view;
    }

    private BenchmarkMesh LoadMesh(string? path, string directory)
    {
        var key = path is null ? "<builtin-cube>" : Path.GetFullPath(path, directory);
        if (_meshes.TryGetValue(key, out var mesh)) return mesh;
        if (path is null) mesh = new(CubeData.Vertices(), CubeData.Indices());
        else
        {
            if (!string.Equals(Path.GetExtension(path), ".obj", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Mesh paths must reference static OBJ files; export FBX/Blend first.");
            using var reader = File.OpenText(key);
            mesh = ObjMeshLoader.Load(reader);
        }
        _meshes.Add(key, mesh);
        return mesh;
    }

    private float Radius(BenchmarkMesh mesh)
    {
        if (_radii.TryGetValue(mesh, out var radius)) return radius;
        var squared = 0f;
        foreach (var vertex in mesh.Vertices)
        {
            var p = vertex.Position;
            squared = MathF.Max(squared, p.X * p.X + p.Y * p.Y + p.Z * p.Z);
        }
        radius = MathF.Sqrt(squared);
        _radii.Add(mesh, radius);
        return radius;
    }

    private static void CheckCount(long count)
    {
        if (count is < 1 or > 10000) throw new ArgumentOutOfRangeException(nameof(count), "Scene needs 1..10000 objects in total.");
    }

    private static string? Value(string[] args, string name)
    {
        var index = Array.IndexOf(args, name);
        if (index < 0) return null;
        if (index + 1 >= args.Length || string.IsNullOrWhiteSpace(args[index + 1]) || args[index + 1].StartsWith("--"))
            throw new ArgumentException($"{name} needs a value.");
        return args[index + 1];
    }
}
