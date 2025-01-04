using System.Numerics;
using System.Runtime.CompilerServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Perlin;

public class CurlNoise3D : INoise<Vector3, Vector3>
{
    [SerializableField, ShowInInspector] private readonly GradientNoise3D _noise1;
    [SerializableField, ShowInInspector] private readonly GradientNoise3D _noise2;

    public CurlNoise3D(GradientNoise3D noise1, GradientNoise3D noise2)
    {
        _noise1 = noise1;
        _noise2 = noise2;
    }

    public CurlNoise3D(ulong seed)
    {
        var random = new Random(seed);
        _noise1 = new GradientNoise3D(random.NextULong());
        _noise2 = new GradientNoise3D(random.NextULong());
    }

    public Vector3 Generate(Vector3 value)
    {
        return Vector3.Cross(_noise1.Generate(value), _noise2.Generate(value));
    }
}