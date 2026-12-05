using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeComputePassScenario
{
    internal const string Source = """"
        Shader "MixedComputePipeline"
        {
            RenderTarget "Base"
            {
                ColorFormats Rgba8
                DepthFormat None
                Storage On
            }
            RenderTarget "Intermediate"
            {
                ColorFormats Rgba8 Rgba8
                DepthFormat None
                Storage On
            }
            RenderTarget "Raster"
            {
                ColorFormats Rgba8
                DepthFormat Depth32FloatStencil8
            }
            Pass "Generate"
            {
                Target "Base"
                Draw Compute
                Threads 8 8 1
                Dispatch Auto
                Compute = """
                void main(uint3 id : SV_DispatchThreadID)
                {
                    float2 uv = (float2(id.xy)+0.5)/float2(RuneOutputSize());
                    RuneStore(id.xy,float4(uv * RuneSampleColor(uv).r,0.25,1));
                }
                """
            }
            Pass "Rasterize"
            {
                Target "Raster"
                Draw Fullscreen
                ClearDepth 0.5
                InputColor "Base"
                DepthTest Off
                DepthWrite Off
                Fragment = """
                float4 main(float2 uv : TEXCOORD0) : SV_Target { return RuneSampleColor(uv); }
                """
            }
            Pass "Copy"
            {
                Target "Intermediate"
                OutputColor 1
                InputColor "Raster"
                InputDepth "Raster"
                Threads 4 4 1
                Dispatch 32 32 1
                Compute = """
                [numthreads(4,4,1)]
                void main(uint3 id : SV_DispatchThreadID)
                {
                    float2 uv = (float2(id.xy)+0.5)/float2(RuneOutputSize());
                    float4 color = RuneSampleColor(uv);
                    RuneStore(id.xy,float4(color.rgb * (2 * RuneSampleDepth(uv)),color.a));
                }
                """
            }
            Pass "CopyBack"
            {
                Target "Base"
                Draw Compute
                InputColor "Intermediate" 1
                Dispatch Auto
                Compute = """
                void main(uint3 id : SV_DispatchThreadID)
                {
                    float2 uv = (float2(id.xy)+0.5)/float2(RuneOutputSize());
                    RuneStore(id.xy,RuneSampleColor(uv));
                }
                """
            }
            Pass "Display"
            {
                Target Window
                Draw Fullscreen
                InputColor "Base"
                DepthTest Off
                DepthWrite Off
                Fragment = """
                float4 main(float2 uv : TEXCOORD0) : SV_Target { return RuneSampleColor(uv); }
                """
            }
        }
        """";

    internal static void Run(string compilerPath, ForgeRenderTargetColorFormat intermediateFormat = ForgeRenderTargetColorFormat.Rgba8)
    {
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try { RunCore(compilerPath,intermediateFormat); }
        finally { ForgeLogging.SetCallback(null); }
        if (!errors.IsEmpty) throw new InvalidOperationException("Compute Vulkan validation errors:\n" + string.Join("\n",errors.Distinct().Take(8)));
    }

    private static void RunCore(string compilerPath, ForgeRenderTargetColorFormat intermediateFormat)
    {
        var device = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE");
        using var context = string.IsNullOrWhiteSpace(device) ? ForgeContext.CreateVulkan(true) : ForgeContext.CreateVulkan(device,true);
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Rune compute passes" });
        var parsed = RuneShaderDefinition.Parse(Source);
        var shader = new RuneShaderDefinition(parsed.Name,[],[],parsed.Passes,parsed.RenderTargets.Select(target => target.Name == "Intermediate"
            ? new ShaderRenderTargetDefinition(target.Name,[ForgeRenderTargetColorFormat.Rgba8,intermediateFormat],ForgeRenderTargetDepthFormat.None,storage:true) : target));
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        using (var raw = context.CreateComputeProgram(compiler.CompileCompute(shader,"Generate")))
        using (var target = context.CreateRenderTarget(new(17,19) { Storage = true, DepthFormat = ForgeRenderTargetDepthFormat.None }))
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No direct compute frame."))
        {
            frame.Dispatch(raw,target,3,3); frame.Present();
            var pixels = target.ReadColorRgba8();
            if (Math.Abs(pixels[0] - 255f/34) > 1 || pixels[2] != 64 || pixels[3] != 255)
                throw new InvalidOperationException("Direct compute dispatch or its default input texture is incorrect.");
            using var feedback = window.BeginFrame() ?? throw new InvalidOperationException("No compute feedback frame.");
            using var color = target.GetColorTexture(); feedback.Dispatch(raw,target,3,3,inputColor:color);
            try { feedback.Present(); throw new InvalidOperationException("Compute feedback was not rejected."); }
            catch (ForgeException error) when (error.Message.Contains("own output",StringComparison.Ordinal)) { }
        }
        foreach (var precompiled in new[] { false, true })
        {
            IShaderDefinitionSource definition = shader;
            if (precompiled)
            {
                var passes = shader.Passes.Select(pass =>
                {
                    var stages = pass.Execution?.Draw == ShaderPassDrawMode.Compute
                        ? new[] { ShaderStageDefinition.FromSpirV(ShaderType.ComputeShader,compiler.CompileCompute(shader,pass.Name!).Shader.Code) }
                        : GraphicsStages(pass);
                    return new ShaderPassDefinition(pass.Name,stages,pass.RenderState,pass.Execution);
                }).ToArray();
                definition = new SpirVShaderDefinition(shader.Name,[],[],passes,shader.RenderTargets);
                ShaderStageDefinition[] GraphicsStages(ShaderPassDefinition pass)
                {
                    var material = compiler.Compile(shader,pass.Name);
                    return [ShaderStageDefinition.FromSpirV(ShaderType.VertexShader,material.Vertex.Code),ShaderStageDefinition.FromSpirV(ShaderType.FragmentShader,material.Fragment.Code)];
                }
            }
            using var pipeline = context.CreateRenderPipeline(definition,precompiled ? VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slangc") : compiler);
            foreach (var size in new uint[] { 17, 33, 33 })
            {
                if (!window.Update()) throw new InvalidOperationException("Compute test window closed.");
                using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No compute frame.");
                pipeline.Execute(frame,size,size+2); frame.Present();
                var pixels = pipeline.ReadColorRgba8("Base");
                if (pixels.Length != size * (size+2) * 4) throw new InvalidOperationException("Compute target resize was not applied.");
                foreach (var point in new (uint X,uint Y)[] { (0,0),(size/2,(size+2)/2),(size-1,size+1) })
                {
                    var pixel = checked((int)(4 * (point.Y * size + point.X)));
                    var r = (point.X+0.5f)/size*255; var g = (point.Y+0.5f)/(size+2)*255;
                    if (Math.Abs(pixels[pixel]-r) > 2 || Math.Abs(pixels[pixel+1]-g) > 2 || Math.Abs(pixels[pixel+2]-64) > 1 || pixels[pixel+3] != 255)
                        throw new InvalidOperationException($"Compute/raster pixel {point} was {pixels[pixel]},{pixels[pixel+1]},{pixels[pixel+2]},{pixels[pixel+3]}.");
                }
                try { pipeline.ReadColorRgba8("Intermediate",0); throw new InvalidOperationException("Compute incorrectly initialized an unwritten attachment."); }
                catch (ForgeException) { }
            }
            // Cancel queued dispatches, then reuse the pipeline and dispose it before submission.
            using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No compute cancellation frame.")) pipeline.Execute(frame,33,35);
            using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No compute recovery frame."))
            { pipeline.Execute(frame,33,35); pipeline.Dispose(); frame.Present(); }
        }
    }
}
