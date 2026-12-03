using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeAutomaticCameraScenario
{
    private const string Vertex = Check + "float4 main(float3 p : POSITION) : SV_Position { return CameraMatches() ? float4(p.xy,0,1) : float4(10,10,0,1); }";
    private const string Check = """
        bool CameraMatches()
        {
            float4 coefficients = float4(Projection[0][0],Projection[1][1],Projection[2][2],Projection[2][3]);
            bool valid = all(abs(coefficients-ExpectedCamera) < 0.00001);
            for (int column = 0; column < 4; column++)
            {
                float4 basis = float4(0,0,0,0); basis[column] = 1;
                valid = valid && all(abs(mul(InverseProjection,mul(Projection,basis))-basis) < 0.0001);
            }
            return valid;
        }
        """;
    private const string Fragment = Check + """
        [[vk::binding(0,0)]] cbuffer NativeFrame { float4 NativeColumns[15]; };
        float4 main() : SV_Target
        {
            bool valid = CameraMatches();
            for (int column = 0; column < 4; column++)
            {
                float4 basis = float4(0,0,0,0); basis[column] = 1;
                valid = valid && all(abs(mul(Projection,basis)-NativeColumns[8+column]) < 0.00001);
            }
            return valid ? float4(0,1,0,1) : float4(1,0,0,1);
        }
        """;
    private const string Compute = Check + """
        void main(uint3 id : SV_DispatchThreadID)
        { RuneStore(id.xy,CameraMatches() ? float4(0,1,0,1) : float4(1,0,0,1)); }
        """;

    internal static RuneShaderDefinition Definition() => new("AutomaticCamera",
        [new(ShaderPropertyType.Vector4,"ExpectedCamera","(0,0,0,0)")],
        [new(ShaderBindingSourceKind.Engine,"Projection","Projection"),new(ShaderBindingSourceKind.Engine,"InverseProjection","InverseProjection")],
        [
            Graphics("Scene","Scaled",ShaderPassDrawMode.Scene),
            new("Compute",[new(ShaderType.ComputeShader,ShaderSourceLanguage.Rune,"main",null,Compute)],null,new() { Target = "Storage", Draw = ShaderPassDrawMode.Compute }),
            Graphics("Fullscreen","Fixed",ShaderPassDrawMode.Fullscreen)
        ],
        [
            new("Scaled",[ForgeRenderTargetColorFormat.Rgba8],ForgeRenderTargetDepthFormat.None,scale:.5f),
            new("Storage",[ForgeRenderTargetColorFormat.Rgba8],ForgeRenderTargetDepthFormat.None,width:17,height:29,storage:true),
            new("Fixed",[ForgeRenderTargetColorFormat.Rgba8],ForgeRenderTargetDepthFormat.None,width:19,height:31)
        ]);

    private static ShaderPassDefinition Graphics(string name, string target, ShaderPassDrawMode mode) => new(name,
        [new(ShaderType.VertexShader,ShaderSourceLanguage.Rune,"main",null,Vertex),new(ShaderType.FragmentShader,ShaderSourceLanguage.Rune,"main",null,Fragment)],
        new() { DepthTest = false, DepthWrite = false },new() { Target = target, Draw = mode });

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
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Automatic pass cameras" });
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)),new ForgeVertex(new(3,-1,0),new(2,0),new(0,0,1)),new ForgeVertex(new(-1,3,0),new(0,2),new(0,0,1))],[0u,1u,2u]);
        var shader = Definition(); var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        var compiledPasses = shader.Passes.Select(pass =>
        {
            var stages = pass.Execution!.Draw == ShaderPassDrawMode.Compute
                ? new[] { ShaderStageDefinition.FromSpirV(ShaderType.ComputeShader,compiler.CompileCompute(shader,pass.Name!).Shader.Code) }
                : CompileGraphics(pass);
            return new ShaderPassDefinition(pass.Name,stages,pass.RenderState,pass.Execution);
        }).ToArray();
        ShaderStageDefinition[] CompileGraphics(ShaderPassDefinition pass)
        {
            var material = compiler.Compile(shader,pass.Name);
            return [ShaderStageDefinition.FromSpirV(ShaderType.VertexShader,material.Vertex.Code),ShaderStageDefinition.FromSpirV(ShaderType.FragmentShader,material.Fragment.Code)];
        }
        var compiled = new SpirVShaderDefinition(shader.Name,shader.Properties,shader.Bindings,compiledPasses,shader.RenderTargets);
        foreach (var precompiled in new[] { false, true })
        {
            using var pipeline = context.CreateRenderPipeline(precompiled ? compiled : shader,precompiled ? VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slangc") : compiler);
            foreach (var size in new (uint Width,uint Height)[] { (40,30),(43,17),(43,17) })
            {
                var view = new ForgeView { VerticalFieldOfView = size.Width == 40 ? .7f : 1.2f, NearPlane = .2f, FarPlane = 40 };
                var sceneView = view with { VerticalFieldOfView = .4f, NearPlane = .05f, FarPlane = 250 };
                foreach (var pass in shader.Passes)
                {
                    var target = shader.RenderTargets.Single(target => target.Name == pass.Execution!.Target).GetOptions(size.Width,size.Height);
                    var projection = (pass.Name == "Scene" ? sceneView : view).GetProjection(target.Width,target.Height);
                    pipeline.GetParameters(pass.Name!).SetVector("ExpectedCamera",new FVector4(projection.M00,projection.M11,projection.M22,projection.M23));
                }
                using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No automatic camera frame.");
                pipeline.Execute(frame,size.Width,size.Height,pass =>
                {
                    pass.Frame.Draw(mesh,pass.Material);
                    // SetView updates the entire pass, including the draw already queued above.
                    pass.Frame.SetView(sceneView);
                    pass.Frame.Draw(mesh,pass.Material);
                },view:view);
                frame.Present();
                foreach (var target in shader.RenderTargets)
                {
                    var pixels = pipeline.ReadColorRgba8(target.Name);
                    for (var index = 0; index < pixels.Length; index += 4)
                        if (pixels[index] != 0 || pixels[index+1] != 255 || pixels[index+2] != 0 || pixels[index+3] != 255)
                            throw new InvalidOperationException($"Automatic camera mismatch in {target.Name}, viewport {size}.");
                }
            }
        }
    }
}
