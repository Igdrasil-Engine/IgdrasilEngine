using System.Diagnostics;
using IgdrasilEngine.Engine.Mathematics.Transforms;
using IgdrasilEngine.Engine.Mathematics.Transforms.Fourier;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilProjectTests.Tests.Unit.Math;

[TestFixture]
public class FTransform3DTests
{
    private const int Size = 10_000;

    private static FVector2 Func(float x)
    {
        return new FVector2(
            7 * MathF.Sin(2f * MathF.PI * x)
            + MathF.Cos(5f * MathF.PI * x)
            + 3 * MathF.Cos(13f * MathF.PI * x),
            0
        );
    }

    [Test]
    public void TestFFT()
    {
        var transform = new FastFourierTransform();
        var wave = new FVector2[Size];
        for (var i = 0; i < wave.Length; i++)
            wave[i] = Func((float)i / wave.Length);
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var freq = transform.Transform(wave);
        var recovered = transform.Inverse(freq);
        stopwatch.Stop();
        Console.WriteLine(stopwatch.Elapsed);
        
        // Console.WriteLine(string.Join(" ", wave.Select(f => $"{f:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", freq.Select(x => $"{x.Length:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", recovered.Select(f => $"{f:F}")) + "\n");

        for (var i = 0; i < wave.Length; i++)
        {
            Assert.That(recovered[i].X, Is.EqualTo(wave[i].X).Within(1e-1f));
            Assert.That(recovered[i].Y, Is.EqualTo(wave[i].Y).Within(1e-1f));
        }
    }
    [Test]
    public void TestFFT2()
    {
        var transform = new FastFourierTransformRadix2();
        var wave = new FVector2[Size];
        for (var i = 0; i < wave.Length; i++)
            wave[i] = Func((float)i / wave.Length);
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var freq = transform.Transform(wave);
        var recovered = transform.Inverse(freq);
        stopwatch.Stop();
        Console.WriteLine(stopwatch.Elapsed);
        
        // Console.WriteLine(string.Join(" ", wave.Select(f => $"{f:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", freq.Select(x => $"{x.Length:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", recovered.Select(f => $"{f:F}")) + "\n");
        
        for (var i = 0; i < wave.Length; i++)
        {
            Assert.That(recovered[i].X, Is.EqualTo(wave[i].X).Within(1e-1f));
            Assert.That(recovered[i].Y, Is.EqualTo(wave[i].Y).Within(1e-1f));
        }
    }
    [Test]
    public void TestDFT()
    {
        var transform = new DiscreteFourierTransform();
        var wave = new FVector2[Size];
        for (var i = 0; i < wave.Length; i++)
            wave[i] = Func((float)i / wave.Length);
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var freq = transform.Transform(wave);
        var recovered = transform.Inverse(freq);
        stopwatch.Stop();
        Console.WriteLine(stopwatch.Elapsed);
        
        // Console.WriteLine(string.Join(" ", wave.Select(f => $"{f:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", freq.Select(x => $"{x.Length:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", recovered.Select(f => $"{f:F}")) + "\n");
        
        for (var i = 0; i < wave.Length; i++)
        {
            Assert.That(recovered[i].X, Is.EqualTo(wave[i].X).Within(1e-1f));
            Assert.That(recovered[i].Y, Is.EqualTo(wave[i].Y).Within(1e-1f));
        }
    }
    
    [Test]
    public void TestDHT()
    {
        var transform = new DiscreteHartleyTransform();
        var wave = new float[Size];
        for (var i = 0; i < wave.Length; i++)
            wave[i] = Func((float)i / wave.Length).X;
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var freq = transform.Transform(wave);
        var recovered = transform.Inverse(freq);
        stopwatch.Stop();
        Console.WriteLine(stopwatch.Elapsed);
        
        // Console.WriteLine(string.Join(" ", wave.Select(f => $"{f:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", freq.Select(f => $"{f:F}")) + "\n");
        // Console.WriteLine(string.Join(" ", recovered.Select(f => $"{f:F}")) + "\n");
        
        for (var i = 0; i < wave.Length; i++)
            Assert.That(recovered[i], Is.EqualTo(wave[i]).Within(1e-1f));
    }
}