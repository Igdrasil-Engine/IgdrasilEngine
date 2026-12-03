using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgePropertiesScenario
{
    internal const string Source = """"
        Shader "Properties"
        {
            Properties
            {
                Float Gain = 0.5
                Vector2 Pair = (0.1, 0.2)
                Vector3 Triple = (0.3, 0.4, 0.5)
                Vector4 Tint = (1, 1, 1, 0.8)
                Matrix2x2 M2 = (0.1, 0.2, 0.3, 0.4)
                Matrix3x3 M3 = (0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9)
                Matrix4x4 M4 = Identity
                Int Mode = -7
                UInt Count = 11
                Bool Enabled = true
                Texture2D Albedo = "asset:red"
                Texture2D Detail = "white"
            }
            Bindings
            {
                Property Gain -> uGain
            }
            RenderTarget "Output"
            {
                ColorFormats Rgba8
                DepthFormat None
                Storage On
            }
            Pass "Compute"
            {
                Target "Output"
                Draw Compute
                Dispatch Auto
                Compute = """
                void main(uint3 id : SV_DispatchThreadID)
                {
                    float r = uGain * Albedo.SampleLevel(float2(0.5),0).r + Pair.x + mul(M2,float2(1,2)).x * 0.1;
                    float g = Triple.y + mul(M3,float3(1,2,3)).x * 0.1;
                    float b = mul(M4,float4(1,2,3,4)).x * 0.1;
                    RuneStore(id.xy,float4(r,g,b,(Enabled && Mode == -7 && Count == 11) ? Tint.w * Detail.SampleLevel(float2(0.5),0).r : 0));
                }
                """
            }
            Pass "Graphics"
            {
                Target Window
                Draw Fullscreen
                DepthTest Off
                DepthWrite Off
                Vertex = """
                struct Output { float4 position : SV_Position; float factor : TEXCOORD0; };
                Output main(float3 position : POSITION)
                {
                    Output o; o.position = float4(position,1); o.factor = Tint.w * Detail.SampleLevel(float2(0.5),0).r; return o;
                }
                """
                Fragment = """
                float4 main(float factor : TEXCOORD0) : SV_Target
                {
                    float r = uGain * Albedo.SampleLevel(float2(0.5),0).r + Pair.x + mul(M2,float2(1,2)).x * 0.1;
                    float g = Triple.y + mul(M3,float3(1,2,3)).x * 0.1;
                    float b = mul(M4,float4(1,2,3,4)).x * 0.1;
                    return float4(r,g,b,(Enabled && Mode == -7 && Count == 11) ? factor : 0);
                }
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
        if (!errors.IsEmpty) throw new InvalidOperationException(string.Join("\n",errors.Distinct().Take(8)));
    }

    private static void RunCore(string compilerPath)
    {
        var device = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE");
        using var context = string.IsNullOrWhiteSpace(device) ? ForgeContext.CreateVulkan(true) : ForgeContext.CreateVulkan(device,true);
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 32, Height = 32, Title = "Rune properties" });
        var shader = RuneShaderDefinition.Parse(Source);
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        var graphics = compiler.Compile(shader,"Graphics");
        var compute = compiler.CompileCompute(shader,"Compute");
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)),
            new ForgeVertex(new(3,-1,0),new(2,0),new(0,0,1)),
            new ForgeVertex(new(-1,3,0),new(0,2),new(0,0,1))],[0u,1u,2u]);
        using var a = context.CreateRenderTarget(new(8,8) { Storage = true, DepthFormat = ForgeRenderTargetDepthFormat.None });
        using var b = context.CreateRenderTarget(new(8,8) { Storage = true, DepthFormat = ForgeRenderTargetDepthFormat.None });
        foreach (var isCompute in new[] { false, true })
        {
            using ForgeParameterizedObject owner = isCompute ? context.CreateComputeProgram(compute) : context.CreateMaterial(graphics);
            using (var missing = window.BeginFrame() ?? throw new InvalidOperationException("No missing-texture frame."))
            {
                try
                {
                    if (owner is ForgeComputeProgram program) missing.Dispatch(program,a,1);
                    else missing.Draw(mesh,(ForgeMaterial)owner);
                    throw new InvalidOperationException("An unresolved texture default was accepted.");
                }
                catch (InvalidOperationException error) when (error.Message.Contains("not loaded",StringComparison.Ordinal)) { }
            }
            try { owner.LoadTextures(_ => null!); throw new InvalidOperationException("A null texture resolver result was accepted."); }
            catch (InvalidOperationException error) when (error.Message.Contains("loader returned null",StringComparison.Ordinal)) { }
            owner.SetMatrix("M4",new FMatrix4x4(.1f,.2f,.3f,.4f,0,1,0,0,0,0,1,0,0,0,0,1));
            var red = context.CreateTexture(1,1,[102,0,0,255],false);
            owner.Parameters.LoadTextures(path => path == "asset:red" ? red : throw new InvalidOperationException(path));
            owner.LoadTextures(_ => throw new InvalidOperationException("Assigned textures were loaded twice."));
            red.Dispose();
            using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No property frame.");
            Queue(a);
            owner.SetFloat("Gain",.25f); owner.SetVector("Pair",new FVector2(.2f,.1f));
            owner.SetVector("Triple",new FVector3(.3f,.2f,.5f)); owner.SetVector("Tint",new FVector4(1,1,1,.6f));
            owner.SetInt("Mode",-7); owner.SetUInt("Count",11); owner.SetBool("Enabled",true);
            owner.SetMatrix("M2",new FMatrix2x2(.2f,.1f,.4f,.3f));
            owner.SetMatrix("M3",FMatrix3x3.Identity);
            using (var green = context.CreateTexture(1,1,[204,255,0,255],false)) owner.SetTexture("Albedo",green);
            using (var detail = context.CreateTexture(1,1,[128,0,0,255],false)) owner.SetTexture("Detail",detail);
            Queue(b); owner.Dispose(); frame.Present();
            Check(a.ReadColorRgba8(),.35f,.54f,.30f,.8f);
            Check(b.ReadColorRgba8(),.44f,.30f,.30f,.6f*128/255);
            void Queue(ForgeRenderTarget target)
            {
                if (owner is ForgeComputeProgram program) frame.Dispatch(program,target,1);
                else { frame.BeginPass(target); frame.Draw(mesh,(ForgeMaterial)owner); frame.EndPass(); }
            }
        }
        // A precompiled pipeline uses the same property metadata without slangc at runtime.
        var compiled = new SpirVShaderDefinition(shader.Name,shader.Properties,shader.Bindings,[
            new ShaderPassDefinition("Compute",[ShaderStageDefinition.FromSpirV(ShaderType.ComputeShader,compute.Shader.Code)],shader.Passes[0].RenderState,shader.Passes[0].Execution),
            new ShaderPassDefinition("Graphics",[ShaderStageDefinition.FromSpirV(ShaderType.VertexShader,graphics.Vertex.Code),ShaderStageDefinition.FromSpirV(ShaderType.FragmentShader,graphics.Fragment.Code)],shader.Passes[1].RenderState,shader.Passes[1].Execution)],shader.RenderTargets);
        using var pipeline = context.CreateRenderPipeline(compiled,VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slangc"));
        using (var red = context.CreateTexture(1,1,[102,0,0,255],false)) pipeline.Parameters.LoadTextures(_ => red);
        pipeline.Parameters.SetFloat("Gain",.25f);
        pipeline.GetParameters("Compute").SetFloat("Gain",.9f); // A later shared change overwrites this override.
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No pipeline frame."))
        { pipeline.Execute(frame,8,8); frame.Present(); }
        Check(pipeline.ReadColorRgba8("Output"),.25f,.54f,.1f,.8f);
        pipeline.GetParameters("Compute").SetFloat("Gain",.5f);
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No override frame."))
        { pipeline.Execute(frame,8,8); frame.Present(); }
        Check(pipeline.ReadColorRgba8("Output"),.35f,.54f,.1f,.8f);
        pipeline.Parameters.SetTexture("Albedo",null); pipeline.ApplyParameters();
        pipeline.GetParameters("Compute").SetFloat("Gain",.1f);
        using (var frame = window.BeginFrame() ?? throw new InvalidOperationException("No white override frame."))
        { pipeline.Execute(frame,8,8); frame.Present(); }
        Check(pipeline.ReadColorRgba8("Output"),.25f,.54f,.1f,.8f);
        // Named textures follow the same attachment-feedback rules as InputColor.
        foreach (var isCompute in new[] { false, true })
        {
            using ForgeParameterizedObject owner = isCompute ? context.CreateComputeProgram(compute) : context.CreateMaterial(graphics);
            using var input = a.GetColorTexture(); owner.SetTexture("Albedo",input);
            using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No property feedback frame.");
            if (owner is ForgeComputeProgram program) frame.Dispatch(program,a,1);
            else { frame.BeginPass(a); frame.Draw(mesh,(ForgeMaterial)owner); frame.EndPass(); }
            try { frame.Present(); throw new InvalidOperationException("Named texture feedback was accepted."); }
            catch (ForgeException error) when (error.Message.Contains("own",StringComparison.Ordinal)) { }
        }
    }

    private static void Check(byte[] pixels, float r, float g, float b, float a)
    {
        var expected = new[] { r,g,b,a };
        for (var index = 0; index < pixels.Length; index++)
            if (Math.Abs(pixels[index]-expected[index%4]*255) > 2)
                throw new InvalidOperationException($"Property pixel component {index} was {pixels[index]}, expected {expected[index%4]*255}.");
    }
}
