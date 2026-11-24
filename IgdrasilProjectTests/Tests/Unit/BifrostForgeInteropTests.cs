using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class BifrostForgeInteropTests
{
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("RTX\0Intel")]
    public void RejectsInvalidGpuNameBeforeCallingNativeCode(string deviceName)
    {
        Assert.Throws<ArgumentException>(new TestDelegate(() => ForgeContext.CreateVulkan(deviceName)));
    }

    [Test]
    public void VertexAndMatrixLayoutMatchNativeAbi()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Marshal.SizeOf<ForgeVertex>(), Is.EqualTo(32));
            Assert.That(Marshal.OffsetOf<ForgeVertex>(nameof(ForgeVertex.Position)).ToInt32(), Is.Zero);
            Assert.That(Marshal.OffsetOf<ForgeVertex>(nameof(ForgeVertex.UV)).ToInt32(), Is.EqualTo(12));
            Assert.That(Marshal.OffsetOf<ForgeVertex>(nameof(ForgeVertex.Normal)).ToInt32(), Is.EqualTo(20));
            Assert.That(Marshal.SizeOf<FMatrix4x4>(), Is.EqualTo(64));
            Assert.That(Marshal.SizeOf<FVector2>(), Is.EqualTo(8));
            Assert.That(Marshal.SizeOf<FVector3>(), Is.EqualTo(12));
            Assert.That(Marshal.SizeOf<FVector4>(), Is.EqualTo(16));
            Assert.That(Marshal.SizeOf<ForgeNativeString>(), Is.EqualTo(16));
            Assert.That(Marshal.SizeOf<ForgeNativeLogMessage>(), Is.EqualTo(64));
            Assert.That(Marshal.OffsetOf<ForgeNativeLogMessage>(nameof(ForgeNativeLogMessage.Message)).ToInt32(), Is.EqualTo(24));
        }
    }

    [Test]
    public void IgdrasilMathPackingPreservesTranslationRotationAndColumnVectorSemantics()
    {
        var matrix = FMatrix4x4.Identity;
        FMatrix4x4.Translate(ref matrix, new FVector3(3, -2, 5));
        FMatrix4x4.RotateY(ref matrix, -0.2f);
        FMatrix4x4.RotateX(ref matrix, 0.4f);
        var input = new FVector4(1, 2, -3, 1);
        var expected = matrix * input;
        var packed = ForgeMatrixPacking.ToNative(matrix);
        var raw = MemoryMarshal.Cast<FMatrix4x4, float>(MemoryMarshal.CreateReadOnlySpan(ref packed, 1));
        float[] v = [input.X, input.Y, input.Z, input.W];
        var output = new float[4];
        for (var row = 0; row < 4; row++)
            for (var column = 0; column < 4; column++) output[row] += raw[column * 4 + row] * v[column];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(output[0], Is.EqualTo(expected.X).Within(0.00001f));
            Assert.That(output[1], Is.EqualTo(expected.Y).Within(0.00001f));
            Assert.That(output[2], Is.EqualTo(expected.Z).Within(0.00001f));
            Assert.That(output[3], Is.EqualTo(expected.W).Within(0.00001f));
        }
    }

    [Test]
    public void ExistingCompiledArtifactsCanSupplyForgeMaterialStages()
    {
        var vertex = Artifact(ShaderType.VertexShader);
        var fragment = Artifact(ShaderType.FragmentShader);
        var description = ForgeMaterialDescription.FromArtifacts(vertex, fragment);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(description.Vertex.Format, Is.EqualTo("spirv"));
            Assert.That(description.Fragment.Format, Is.EqualTo("spirv"));
            Assert.That(description.Vertex.Code, Is.SameAs(vertex.Data));
            Assert.That(description.Fragment.Code, Is.SameAs(fragment.Data));
        }
    }

    [Test]
    public void ArtifactBridgeRejectsWrongStagesOrUnsupportedRepresentation()
    {
        Assert.Throws<ArgumentException>(new TestDelegate(() => ForgeMaterialDescription.FromArtifacts(Artifact(ShaderType.FragmentShader), Artifact(ShaderType.VertexShader))));
        Assert.Throws<NotSupportedException>(new TestDelegate(() => ForgeMaterialDescription.FromArtifacts(Artifact(ShaderType.VertexShader, ShaderArtifactFormat.SourceText), Artifact(ShaderType.FragmentShader))));
        Assert.Throws<NotSupportedException>(new TestDelegate(() => ForgeMaterialDescription.FromArtifacts(Artifact(ShaderType.VertexShader, entry: "other"), Artifact(ShaderType.FragmentShader))));
    }

    private static CompiledShaderArtifact Artifact(ShaderType stage, ShaderArtifactFormat format = ShaderArtifactFormat.SpirV, string entry = "main") =>
        new(stage, format, [3, 2, 35, 7], entry, "Vulkan", "TestCompiler", null);
}
