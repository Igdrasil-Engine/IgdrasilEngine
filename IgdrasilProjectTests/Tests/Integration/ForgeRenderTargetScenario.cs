using System.Globalization;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeRenderTargetScenario
{
    internal static void Run(string compilerPath, bool validation, uint samples = 4)
    {
        var errors = new System.Collections.Concurrent.ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message =>
        {
            if (message.Message.StartsWith("Forge GPU:",StringComparison.Ordinal)) Console.WriteLine(message.Message);
            if (message.Level < ForgeLogLevel.Error) return;
            errors.Enqueue(message.Message);
            Console.Error.WriteLine(message.Message);
        });
        try { RunCore(compilerPath, validation, samples); }
        finally { ForgeLogging.SetCallback(null); }
        if (!errors.IsEmpty) throw new InvalidOperationException("Vulkan validation/resource errors:\n" + string.Join("\n", errors.Distinct().Take(8)));
    }

    private static void RunCore(string compilerPath, bool validation, uint samples)
    {
        var deviceName = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE");
        using var context = string.IsNullOrWhiteSpace(deviceName) ? ForgeContext.CreateVulkan(validation) : ForgeContext.CreateVulkan(deviceName,validation);
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Forge pass verification" });
        using var scene = context.CreateRenderTarget(new(32,32));
        using var composite = context.CreateRenderTarget(new(32,32) { DepthFormat = ForgeRenderTargetDepthFormat.None });
        using var color = scene.GetColorTexture(); using var depth = scene.GetDepthTexture();
        using var white = context.CreateTexture(1,1,[255,255,255,255],false);
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)),
            new ForgeVertex(new(3,-1,0),new(2,0),new(0,0,1)),
            new ForgeVertex(new(-1,3,0),new(0,2),new(0,0,1))], [0u,1u,2u]);
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        using var first = context.CreateMaterial(Shader("Stencil\n{\nRef 1\nPass Replace\n}", 0.25f, "float4(1,0,0,1)"),compiler);
        using var occluded = context.CreateMaterial(Shader("Stencil\n{\nDepthFail IncrementClamp\n}", 0.75f, "float4(0,0,1,1)"),compiler);
        using var stencil = context.CreateMaterial(Shader("DepthTest Off\nDepthWrite Off\nStencil\n{\nRef 2\nCompare Equal\n}", 0.75f, "float4(0,1,0,1)"),compiler);
        var postSource = Shader("DepthTest Off\nDepthWrite Off\nDepthTexture On", 0, "float4(RuneSampleDepth(uv), ColorInput.SampleLevel(uv,0).g, 0, 1)", true);
        var compiledPost = compiler.Compile(postSource);
        var spirvPost = new SpirVShaderDefinition("PrecompiledDepth", [], [],
            [new ShaderPassDefinition("Main", [ShaderStageDefinition.FromSpirV(ShaderType.VertexShader, compiledPost.Vertex.Code),
                ShaderStageDefinition.FromSpirV(ShaderType.FragmentShader, compiledPost.Fragment.Code)], postSource.Passes[0].RenderState)]);
        // Loading the compiled pass must never invoke slangc, including its depth requirement/state.
        using var post = context.CreateMaterial(spirvPost, VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slangc"));
        foreach (var material in new[] { first,occluded,stencil }) material.SetTexture(white);
        post.SetTexture(color); post.SetDepthTexture(depth);
        using var mrt = context.CreateRenderTarget(new(32,32) { ColorFormats = [ForgeRenderTargetColorFormat.Rgba8, ForgeRenderTargetColorFormat.Rgba8], Samples = samples });
        using var mrtSecond = mrt.GetColorTexture(1);
        using var mrtDepth = mrt.GetDepthTexture();
        using var mrtWriter = context.CreateMaterial(Shader($"ColorAttachments 2\nSamples {samples}", 0.25f, "float4(1,0,0,1)", multipleOutputs: true),compiler);
        using var mrtOccluded = context.CreateMaterial(Shader($"ColorAttachments 2\nSamples {samples}", 0.75f, "float4(0,0,1,1)", multipleOutputs: true),compiler);
        mrtWriter.SetTexture(white); mrtOccluded.SetTexture(white);
        var load = new ForgeRenderPassOptions { ColorLoad = ForgeAttachmentLoadOperation.Load, DepthLoad = ForgeAttachmentLoadOperation.Load, StencilLoad = ForgeAttachmentLoadOperation.Load };
        for (var iteration = 0; iteration < 4; iteration++)
        {
            if (!window.Update()) throw new InvalidOperationException("Test window closed unexpectedly.");
            using var frame = window.BeginFrame() ?? throw new InvalidOperationException("Frame acquisition was suspended.");
            frame.SetView(new ForgeView { ClearColor = new FVector4(0,0,0,1) });
            frame.BeginPass(scene); frame.Draw(mesh,first); frame.EndPass();
            frame.BeginPass(scene,load); frame.Draw(mesh,occluded); frame.EndPass();
            frame.BeginPass(scene,load); frame.Draw(mesh,stencil); frame.EndPass();
            frame.BeginPass(composite); frame.Draw(mesh,post); frame.EndPass(); frame.Present();
            var pixels = composite.ReadColorRgba8();
            var center = 4 * (16 * 32 + 16);
            if (Math.Abs(pixels[center]-64) > 1 || pixels[center+1] != 255 || pixels[center+2] != 0 || pixels[center+3] != 255)
                throw new InvalidOperationException($"Depth/stencil composite pixel was {pixels[center]},{pixels[center+1]},{pixels[center+2]},{pixels[center+3]}; expected 64,255,0,255.");
        }
        for (var iteration = 0; iteration < 4; iteration++)
        {
            post.SetTexture(mrtSecond); post.SetDepthTexture(mrtDepth);
            using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No MRT frame.");
            frame.BeginPass(mrt); frame.Draw(mesh,mrtWriter); frame.EndPass();
            frame.BeginPass(mrt,load); frame.Draw(mesh,mrtOccluded); frame.EndPass();
            frame.BeginPass(composite); frame.Draw(mesh,post); frame.EndPass(); frame.Present();
            var firstOutput = mrt.ReadColorRgba8(0); var secondOutput = mrt.ReadColorRgba8(1);
            var composed = composite.ReadColorRgba8(); const int center = 4 * (16 * 32 + 16);
            if (firstOutput[center] != 255 || firstOutput[center+1] != 0 || firstOutput[center+2] != 0 ||
                secondOutput[center] != 0 || secondOutput[center+1] != 255 || secondOutput[center+2] != 0 ||
                Math.Abs(composed[center]-64) > 1 || composed[center+1] != 255)
                throw new InvalidOperationException("MRT/MSAA resolve, depth preservation or indexed sampling returned incorrect pixels.");
        }
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No layout mismatch frame."))
        {
            frame.BeginPass(scene); frame.Draw(mesh,mrtWriter); frame.EndPass();
            ExpectFailure(frame.Present, "requirements do not match");
        }
        using (var edgeMesh = context.CreateMesh([
            new ForgeVertex(new(-0.83f,-0.77f,0),new(0,0),new(0,0,1)),
            new ForgeVertex(new(0.91f,-0.61f,0),new(1,0),new(0,0,1)),
            new ForgeVertex(new(-0.39f,0.87f,0),new(0,1),new(0,0,1))], [0u,1u,2u]))
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No MSAA edge frame."))
        {
            frame.SetView(new ForgeView { ClearColor = new FVector4(0,0,0,1) });
            frame.BeginPass(mrt); frame.Draw(edgeMesh,mrtWriter); frame.EndPass(); frame.Present();
            var pixels = mrt.ReadColorRgba8();
            if (samples > 1 && !Enumerable.Range(0,pixels.Length / 4).Any(pixel => pixels[pixel * 4] is > 0 and < 255))
                throw new InvalidOperationException("MSAA resolve produced no partially covered edge pixels.");
        }
        // Check feedback rejection for attachment one as well as attachment zero.
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No MRT feedback frame."))
        {
            frame.BeginPass(mrt); frame.Draw(mesh,post); frame.EndPass(); ExpectFailure(frame.Present,"own attachments");
        }
        post.SetTexture(color); post.SetDepthTexture(depth);
        // A sampled attachment must never alias the active target, even after earlier successful frames.
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No frame for feedback validation."))
        {
            frame.BeginPass(scene); frame.Draw(mesh,post); frame.EndPass();
            ExpectFailure(frame.Present, "own attachments");
        }
        using var undefined = context.CreateRenderTarget(new(16,16));
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No frame for load validation."))
        {
            frame.BeginPass(undefined,load); frame.EndPass(); ExpectFailure(frame.Present, "Cannot Load");
        }
        // Abandoning a recorded clear must not turn an uninitialized target into valid history.
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No cancellation frame."))
        {
            frame.BeginPass(undefined); frame.EndPass();
        }
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No frame after cancellation."))
        {
            frame.BeginPass(undefined,load); frame.EndPass(); ExpectFailure(frame.Present, "Cannot Load");
        }
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No discard frame."))
        {
            frame.BeginPass(scene, new ForgeRenderPassOptions { DepthStore = ForgeAttachmentStoreOperation.DontCare });
            frame.Draw(mesh,first); frame.EndPass(); frame.Present();
        }
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No frame for discarded depth validation."))
        {
            frame.BeginPass(composite); frame.Draw(mesh,post); frame.EndPass();
            ExpectFailure(frame.Present, "contents are undefined");
        }
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No legacy frame."))
        {
            frame.Draw(mesh,first); frame.Present();
        }
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No window continuation frame."))
        {
            frame.BeginPass(); frame.Draw(mesh,first); frame.EndPass();
            frame.BeginPass(options: load); frame.Draw(mesh,stencil); frame.EndPass(); frame.Present();
        }
        // Recover after rejected frames; depth-only passes must retain attachments until submission completes.
        using var depthOnly = context.CreateRenderTarget(new(16,16) { ColorFormat = ForgeRenderTargetColorFormat.None, DepthFormat = ForgeRenderTargetDepthFormat.Depth32Float });
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No recovery frame."))
        {
            using var depthWriter = context.CreateMaterial(Shader("", 0.25f, "float4(1,1,1,1)"), compiler);
            depthWriter.SetTexture(white);
            frame.BeginPass(depthOnly); frame.Draw(mesh,depthWriter); frame.EndPass(); depthOnly.Dispose(); frame.Present();
        }
    }

    private static void ExpectFailure(Action action, string text)
    {
        try { action(); }
        catch (ForgeException error) when (error.Message.Contains(text, StringComparison.Ordinal)) { return; }
        throw new InvalidOperationException("Expected render pass rejection: " + text);
    }

    private static RuneShaderDefinition Shader(string state, float z, string expression, bool colorInput = false, bool multipleOutputs = false) => RuneShaderDefinition.Parse($$""""
        Shader "PassVerification"
        {
            Pass "Main"
            {
                {{state}}
                Vertex = """
                struct Out { float4 position : SV_Position; float2 uv : TEXCOORD0; };
                Out main(float3 p : POSITION) { Out result; result.position=float4(p.xy,{{z.ToString("R",CultureInfo.InvariantCulture)}},1); result.uv=p.xy*0.5+0.5; return result; }
                """
                Fragment = """
                {{(colorInput ? "[[vk::binding(1,0)]] Sampler2D ColorInput;" : "")}}
                {{(multipleOutputs
                    ? "struct Targets { float4 first : SV_Target0; float4 second : SV_Target1; }; Targets main(float2 uv : TEXCOORD0) { Targets result; result.first = " + expression + "; result.second = float4(0,1,0,1); return result; }"
                    : "float4 main(float2 uv : TEXCOORD0) : SV_Target { return " + expression + "; }")}}
                """
            }
        }
        """");
}
