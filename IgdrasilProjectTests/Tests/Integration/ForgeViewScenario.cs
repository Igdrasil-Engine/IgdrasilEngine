using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeViewScenario
{
    internal static void Run(string compilerPath)
    {
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try { RunCore(compilerPath); }
        finally { ForgeLogging.SetCallback(null); }
        if (!errors.IsEmpty) throw new InvalidOperationException(string.Join("\n",errors.Distinct().Take(8)));
    }

    private static void RunCore(string compilerPath)
    {
        var device = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE");
        using var context = string.IsNullOrWhiteSpace(device) ? ForgeContext.CreateVulkan(true) : ForgeContext.CreateVulkan(device,true);
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Forge projection agreement" });
        var source = RuneShaderDefinition.Parse(""""
            Shader "ProjectionAgreement"
            {
                Properties
                {
                    Matrix4x4 Projection = Identity
                    Matrix4x4 InverseProjection = Identity
                }
                Pass "Verify"
                {
                    Draw Fullscreen
                    DepthTest Off
                    DepthWrite Off
                    Fragment = """
                    // Raw columns avoid depending on a compiler's cbuffer matrix layout.
                    [[vk::binding(0,0)]] cbuffer NativeFrame { float4 NativeColumns[15]; };
                    float4 main(float2 uv : TEXCOORD0) : SV_Target
                    {
                        bool valid = true;
                        for (int column = 0; column < 4; column++)
                        {
                            float4 basis = float4(0,0,0,0); basis[column] = 1;
                            float4 nativeClip = NativeColumns[8+column];
                            valid = valid && all(abs(nativeClip-mul(Projection,basis)) < 0.00001);
                            valid = valid && all(abs(mul(InverseProjection,nativeClip)-basis) < 0.0001);
                            valid = valid && all(abs(nativeClip-mul(RuneProjection,basis)) < 0.00001);
                            valid = valid && all(abs(mul(RuneInverseProjection,nativeClip)-basis) < 0.0001);
                        }
                        return valid ? float4(0,1,0,1) : float4(1,0,0,1);
                    }
                    """
                }
            }
            """");
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        using var material = context.CreateMaterial(compiler.Compile(source));
        using var white = context.CreateTexture(1,1,[255,255,255,255],false); material.SetTexture(white);
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)),
            new ForgeVertex(new(3,-1,0),new(2,0),new(0,0,1)),
            new ForgeVertex(new(-1,3,0),new(0,2),new(0,0,1))],[0u,1u,2u]);
        foreach (var view in new[]
        {
            new ForgeView(),
            new ForgeView { VerticalFieldOfView = .4f, NearPlane = .05f, FarPlane = 250 },
            new ForgeView { VerticalFieldOfView = 1.3f, NearPlane = 1, FarPlane = 10 }
        })
        foreach (var size in new (uint Width,uint Height)[] { (31,17),(17,31),(29,29) })
        {
            using var target = context.CreateRenderTarget(new(size.Width,size.Height) { DepthFormat = ForgeRenderTargetDepthFormat.None });
            var pair = view.GetProjectionMatrices(target.Options.Width,target.Options.Height);
            material.SetMatrix("Projection",pair.Projection);
            material.SetMatrix("InverseProjection",pair.InverseProjection);
            using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No projection frame.");
            frame.BeginPass(target); frame.SetView(view); frame.Draw(mesh,material); frame.EndPass(); frame.Present();
            var pixels = target.ReadColorRgba8();
            for (var index = 0; index < pixels.Length; index += 4)
                if (pixels[index] != 0 || pixels[index+1] != 255 || pixels[index+2] != 0 || pixels[index+3] != 255)
                    throw new InvalidOperationException($"Managed/native projection mismatch for {size}, FOV {view.VerticalFieldOfView}.");
        }
    }
}
