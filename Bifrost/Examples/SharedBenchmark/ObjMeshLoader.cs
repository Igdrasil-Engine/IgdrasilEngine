using System.Globalization;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace Bifrost.Examples.Benchmarks;

// Static benchmark importer, not an engine asset pipeline. Materials and skinning are excluded.
internal static class ObjMeshLoader
{
    internal static BenchmarkMesh Load(TextReader reader)
    {
        var positions = new List<FVector3>();
        var uvs = new List<FVector2>();
        var normals = new List<FVector3>();
        var vertices = new List<ForgeVertex>();
        var indices = new List<uint>();
        var generatedNormals = new List<bool>();
        var lookup = new Dictionary<(int Position, int UV, int Normal), uint>();
        var lineNumber = 0;
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            var comment = line.IndexOf('#');
            if (comment >= 0) line = line[..comment];
            var parts = line.Trim('\0', ' ', '\t', '\r').Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;
            try
            {
                switch (parts[0])
                {
                    case "v": positions.Add(new(Number(parts[1]), Number(parts[2]), Number(parts[3]))); break;
                    case "vt": uvs.Add(new(Number(parts[1]), Number(parts[2]))); break;
                    case "vn": normals.Add(new(Number(parts[1]), Number(parts[2]), Number(parts[3]))); break;
                    case "f":
                        if (parts.Length is not (4 or 5))
                            throw new FormatException("Only triangles and convex quads are supported; triangulate other polygons before importing.");
                        var first = Vertex(parts[1]);
                        var previous = Vertex(parts[2]);
                        for (var i = 3; i < parts.Length; i++)
                        {
                            var current = Vertex(parts[i]);
                            indices.Add(first); indices.Add(previous); indices.Add(current);
                            previous = current;
                        }
                        break;
                }
            }
            catch (Exception error) when (error is FormatException or IndexOutOfRangeException or OverflowException)
            {
                throw new FormatException($"Invalid OBJ at line {lineNumber}: {error.Message}", error);
            }
        }
        if (vertices.Count == 0 || indices.Count == 0) throw new FormatException("OBJ contains no triangle geometry.");
        var result = vertices.ToArray();
        var accumulated = new FVector3[result.Length];
        for (var i = 0; i < indices.Count; i += 3)
        {
            var a = (int)indices[i]; var b = (int)indices[i + 1]; var c = (int)indices[i + 2];
            var ab = result[b].Position - result[a].Position;
            var ac = result[c].Position - result[a].Position;
            var n = new FVector3(ab.Y * ac.Z - ab.Z * ac.Y, ab.Z * ac.X - ab.X * ac.Z, ab.X * ac.Y - ab.Y * ac.X);
            accumulated[a] += n; accumulated[b] += n; accumulated[c] += n;
        }
        var min = result[0].Position; var max = min;
        foreach (var vertex in result)
        {
            var p = vertex.Position;
            min = new(MathF.Min(min.X, p.X), MathF.Min(min.Y, p.Y), MathF.Min(min.Z, p.Z));
            max = new(MathF.Max(max.X, p.X), MathF.Max(max.Y, p.Y), MathF.Max(max.Z, p.Z));
        }
        var extent = max - min;
        var size = MathF.Max(extent.X, MathF.Max(extent.Y, extent.Z));
        if (!(size > 0) || !float.IsFinite(size)) throw new FormatException("OBJ has invalid bounds.");
        var center = min * 0.5f + max * 0.5f;
        for (var i = 0; i < result.Length; i++)
        {
            result[i].Position = (result[i].Position - center) * (2 / size);
            var n = generatedNormals[i] ? accumulated[i] : result[i].Normal;
            var length = MathF.Sqrt(n.X * n.X + n.Y * n.Y + n.Z * n.Z);
            result[i].Normal = length > 1e-20f ? n * (1 / length) : FVector3.Up;
        }
        return new(result, indices.ToArray());

        uint Vertex(string text)
        {
            var refs = text.Split('/');
            if (refs.Length > 3) throw new FormatException("Invalid face vertex.");
            var p = Index(refs[0], positions.Count);
            var uv = refs.Length > 1 && refs[1].Length > 0 ? Index(refs[1], uvs.Count) : -1;
            var normal = refs.Length > 2 && refs[2].Length > 0 ? Index(refs[2], normals.Count) : -1;
            var key = (p, uv, normal);
            if (lookup.TryGetValue(key, out var existing)) return existing;
            var index = checked((uint)vertices.Count);
            var position = positions[p];
            vertices.Add(new(position, uv >= 0 ? uvs[uv] : new FVector2(position.X, position.Z), normal >= 0 ? normals[normal] : default));
            generatedNormals.Add(normal < 0);
            lookup.Add(key, index);
            return index;
        }
    }

    private static float Number(string text)
    {
        var value = float.Parse(text, CultureInfo.InvariantCulture);
        if (!float.IsFinite(value)) throw new FormatException("Non-finite vertex component.");
        return value;
    }

    private static int Index(string text, int count)
    {
        var index = int.Parse(text, CultureInfo.InvariantCulture);
        var resolved = index > 0 ? index - 1 : count + index;
        if (index == 0 || resolved < 0 || resolved >= count) throw new FormatException("Face index is outside the defined attribute array.");
        return resolved;
    }
}
