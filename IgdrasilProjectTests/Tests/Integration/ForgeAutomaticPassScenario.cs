using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeAutomaticPassScenario
{
    internal const string Source = """"
        Shader "AutomaticDepthComposite"
        {
            RenderTarget "Scene"
            {
                Size Viewport
                Scale 0.5
                ColorFormats Rgba8 Rgba8
                DepthFormat Depth32FloatStencil8
                Samples 4
            }
            RenderTarget "Output"
            {
                ColorFormats Rgba8
                DepthFormat None
            }
            Pass "Composite"
            {
                Order 20
                Target "Output"
                InputColor "Scene" 1
                InputDepth "Scene"
                Draw Fullscreen
                DepthTest Off
                DepthWrite Off
                Fragment = """
                float4 main(float2 uv : TEXCOORD0) : SV_Target
                { return float4(RuneSampleDepth(uv), RuneSampleColor(uv).g, 0, 1); }
                """
            }
            Pass "Geometry"
            {
                Order 10
                Target "Scene"
                Draw Scene
                ColorAttachments 2
                Samples 4
                Vertex = """
                float4 main(float3 p : POSITION) : SV_Position { return float4(p.xy, 0.25, 1); }
                """
                Fragment = """
                struct Out { float4 color : SV_Target0; float4 green : SV_Target1; };
                Out main() { Out result; result.color=float4(1,0,0,1); result.green=float4(0,1,0,1); return result; }
                """
            }
            Pass "Display"
            {
                Order 30
                Target Window
                InputColor "Output"
                Draw Fullscreen
                DepthTest Off
                DepthWrite Off
                Fragment = """
                float4 main(float2 uv : TEXCOORD0) : SV_Target { return RuneSampleColor(uv); }
                """
            }
        }
        """";

    internal static void Run(string compilerPath)
    {
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try { RunCore(compilerPath); }
        finally { ForgeLogging.SetCallback(null); }
        if (!errors.IsEmpty) throw new InvalidOperationException("Automatic pass validation errors:\n" + string.Join("\n",errors.Distinct().Take(8)));
    }

    private static void RunCore(string compilerPath)
    {
        var device = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE");
        using var context = string.IsNullOrWhiteSpace(device) ? ForgeContext.CreateVulkan(true) : ForgeContext.CreateVulkan(device,true);
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Rune automatic passes" });
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)), new ForgeVertex(new(3,-1,0),new(2,0),new(0,0,1)),
            new ForgeVertex(new(-1,3,0),new(0,2),new(0,0,1))], [0u,1u,2u]);
        var shader = RuneShaderDefinition.Parse(Source);
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        foreach (var precompiled in new[] { false, true })
        {
            IShaderDefinitionSource definition = shader;
            if (precompiled)
            {
                var passes = shader.Passes.Select(pass =>
                {
                    var material = compiler.Compile(shader,pass.Name);
                    return new ShaderPassDefinition(pass.Name,
                        [ShaderStageDefinition.FromSpirV(ShaderType.VertexShader,material.Vertex.Code),ShaderStageDefinition.FromSpirV(ShaderType.FragmentShader,material.Fragment.Code)],pass.RenderState,pass.Execution);
                }).ToArray();
                definition = new SpirVShaderDefinition(shader.Name,[],[],passes,shader.RenderTargets);
            }
            using var pipeline = context.CreateRenderPipeline(definition,precompiled ? VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slangc") : compiler);
            var callbacks = 0;
            void DrawScene(ForgePassContext pass)
            {
                if (pass.Name != "Geometry") throw new InvalidOperationException("Unexpected scene callback: " + pass.Name);
                callbacks++; pass.Frame.Draw(mesh,pass.Material);
            }
            foreach (uint size in new uint[] { 64, 48, 48 })
            {
                if (!window.Update()) throw new InvalidOperationException("Test window closed.");
                using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No automatic pass frame.");
                pipeline.Execute(frame,size,size,DrawScene); frame.Present();
                var output = pipeline.ReadColorRgba8("Output");
                var pixel = checked((int)(4 * (size / 2 * size + size / 2)));
                if (output.Length != size * size * 4 || Math.Abs(output[pixel]-64) > 1 || output[pixel+1] != 255 || output[pixel+2] != 0 || output[pixel+3] != 255)
                    throw new InvalidOperationException("Automatic ordered MRT/depth composite or target resize returned incorrect pixels.");
                var scene = pipeline.ReadColorRgba8("Scene",1);
                if (scene.Length != (size / 2) * (size / 2) * 4) throw new InvalidOperationException("Relative target scaling was not applied.");
            }
            if (callbacks != 3) throw new InvalidOperationException("Scene passes did not execute exactly once per frame.");
            using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No resize failure frame."))
            {
                try { pipeline.Execute(frame,uint.MaxValue,uint.MaxValue,DrawScene); }
                catch (ForgeException) { }
                pipeline.Execute(frame,48,48,DrawScene); frame.Present();
                if (pipeline.ReadColorRgba8("Output").Length != 48 * 48 * 4)
                    throw new InvalidOperationException("Failed target replacement damaged the previous pipeline resources.");
            }
            using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No callback failure frame."))
            {
                try { pipeline.Execute(frame,48,48,_ => throw new ApplicationException("Scene callback failed")); }
                catch (ApplicationException) { }
                if (!frame.IsDisposed) throw new InvalidOperationException("A failed scene callback did not cancel its frame.");
            }
            using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No recovery frame."))
            {
                pipeline.Execute(frame,48,48,DrawScene); pipeline.Dispose(); frame.Present();
            }
        }
    }
}
