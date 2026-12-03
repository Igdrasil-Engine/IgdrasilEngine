using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeIdentityScenario
{
    internal const string Source = """"
        Shader "Identity"
        {
            Properties
            {
                Float Offset = 0
                UInt ExpectedA = 0
                UInt ExpectedB = 0
                UInt Payload = 4294967295
            }
            RenderTarget "Scene"
            {
                Size Viewport
                ColorFormats Rgba8 Rg32Uint R32Uint Rgba32Uint
                DepthFormat None
                Samples 4
            }
            RenderTarget "Copied"
            {
                Size Viewport
                ColorFormats Rg32Uint
                DepthFormat None
                Storage On
            }
            RenderTarget "Visual"
            {
                Size Viewport
                ColorFormats Rgba8
                DepthFormat None
            }
            Pass "Geometry"
            {
                Target "Scene"
                Draw Scene
                ColorAttachments 4
                Samples 4
                DepthTest Off
                DepthWrite Off
                Vertex = """
                float4 main(float3 position : POSITION) : SV_Position
                { return float4(position.x * 0.5 + Offset, position.y, 0, 1); }
                """
                Fragment = """
                struct Output
                {
                    float4 color : SV_Target0;
                    uint2 ids : SV_Target1;
                    uint scalar : SV_Target2;
                    uint4 exact : SV_Target3;
                };
                Output main()
                {
                    Output o; o.color = float4(1,0,0,1);
                    o.ids = uint2(RuneObjectId(),RuneMaterialId());
                    o.scalar = Payload;
                    o.exact = uint4(Payload,0x80000001u,0x01000001u,0xdeadbeefu);
                    return o;
                }
                """
            }
            Pass "Copy"
            {
                Target "Copied"
                InputIds "Scene" 1
                Draw Compute
                Compute = """
                void main(uint3 id : SV_DispatchThreadID) { RuneStore(id.xy,RuneLoadIds(id.xy)); }
                """
            }
            Pass "Validate"
            {
                Target "Visual"
                Draw Fullscreen
                InputIds "Copied"
                DepthTest Off
                DepthWrite Off
                Fragment = """
                float4 main(float4 position : SV_Position) : SV_Target
                {
                    uint2 ids = RuneLoadIds(uint2(position.xy));
                    bool valid = all(ids == uint2(0,0)) || ids.y == ExpectedA || ids.y == ExpectedB;
                    return float4(valid ? 0 : 1,valid ? 1 : 0,0,1);
                }
                """
            }
        }
        """";

    internal static void Run(string compilerPath, uint samples = 4)
    {
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try { RunCore(compilerPath,samples); }
        finally { ForgeLogging.SetCallback(null); }
        if (!errors.IsEmpty) throw new InvalidOperationException(string.Join("\n",errors.Distinct().Take(8)));
    }

    private static void RunCore(string compilerPath, uint samples)
    {
        var device = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE");
        using var context = string.IsNullOrWhiteSpace(device) ? ForgeContext.CreateVulkan(true) : ForgeContext.CreateVulkan(device,true);
        using var window = context.OpenWindow(new ForgeWindowOptions { Width = 32, Height = 32, Title = "Forge exact identities" });
        var source = Source.Replace("Samples 4",$"Samples {samples}",StringComparison.Ordinal);
        var shader = RuneShaderDefinition.Parse(source);
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        using var materialA = context.CreateMaterial(compiler.Compile(shader,"Geometry"));
        using var materialB = context.CreateMaterial(compiler.Compile(shader,"Geometry"));
        if (materialA.MaterialId == 0 || materialA.MaterialId == materialB.MaterialId) throw new InvalidOperationException("Material instances share IDs.");
        if (!context.TryGetMaterial(materialA.MaterialId,out var resolved) || !ReferenceEquals(resolved,materialA)) throw new InvalidOperationException("Material ID lookup is incorrect.");
        using var white = context.CreateTexture(1,1,[255,255,255,255],false);
        materialA.SetTexture(white); materialB.SetTexture(white);
        materialA.SetFloat("Offset",-.5f); materialB.SetFloat("Offset",.5f);
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)),
            new ForgeVertex(new(1,-1,0),new(1,0),new(0,0,1)),
            new ForgeVertex(new(-1,1,0),new(0,1),new(0,0,1))],[0u,1u,2u]);
        var entity = Guid.NewGuid();
        // The precompiled path must preserve input attachments and exact integer formats too.
        var passes = shader.Passes.Select(pass =>
        {
            var stages = pass.Execution!.Draw == ShaderPassDrawMode.Compute
                ? new[] { ShaderStageDefinition.FromSpirV(ShaderType.ComputeShader,compiler.CompileCompute(shader,pass.Name!).Shader.Code) }
                : Graphics(pass);
            return new ShaderPassDefinition(pass.Name,stages,pass.RenderState,pass.Execution);
        }).ToArray();
        ShaderStageDefinition[] Graphics(ShaderPassDefinition pass)
        {
            var code = compiler.Compile(shader,pass.Name);
            return [ShaderStageDefinition.FromSpirV(ShaderType.VertexShader,code.Vertex.Code),ShaderStageDefinition.FromSpirV(ShaderType.FragmentShader,code.Fragment.Code)];
        }
        var compiled = new SpirVShaderDefinition(shader.Name,shader.Properties,shader.Bindings,passes,shader.RenderTargets);
        foreach (var precompiled in new[] { false, true })
        {
            using var pipeline = context.CreateRenderPipeline(precompiled ? compiled : shader,precompiled ? VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slangc") : compiler);
            pipeline.Parameters.SetUInt("ExpectedA",materialA.MaterialId); pipeline.Parameters.SetUInt("ExpectedB",materialB.MaterialId);
            foreach (var mode in new[] { ForgeObjectIdMode.EntityMesh,ForgeObjectIdMode.Entity })
            foreach (var size in new uint[] { 17, 23, 23 })
            {
                var a = context.ObjectIds.GetOrCreate(entity,0,mode); var b = context.ObjectIds.GetOrCreate(entity,1,mode);
                if ((a == b) != (mode == ForgeObjectIdMode.Entity)) throw new InvalidOperationException("Object identity grouping is incorrect.");
                using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No identity frame.");
                pipeline.Execute(frame,size,size,pass =>
                {
                    frame.SetObjectIdentity(entity,0,mode); frame.Draw(mesh,materialA);
                    frame.SetObjectIdentity(entity,1,mode); frame.Draw(mesh,materialB);
                },view:new ForgeView { ClearColor = new(.37f,.42f,.51f,1) });
                frame.Present();
                var ids = pipeline.ReadColorUint32("Scene",1);
                var copied = pipeline.ReadColorUint32("Copied");
                if (!ids.SequenceEqual(copied)) throw new InvalidOperationException("Compute did not copy exact integer IDs.");
                var scalar = pipeline.ReadColorUint32("Scene",2); var exact = pipeline.ReadColorUint32("Scene",3);
                var visibleA = false; var visibleB = false; var background = false;
                for (var pixel = 0; pixel < scalar.Length; pixel++)
                {
                    var objectId = ids[pixel*2]; var materialId = ids[pixel*2+1];
                    var isA = objectId == a && materialId == materialA.MaterialId; var isB = objectId == b && materialId == materialB.MaterialId;
                    var empty = objectId == 0 && materialId == 0;
                    if (!isA && !isB && !empty) throw new InvalidOperationException($"MSAA invented an identity pair {objectId},{materialId}.");
                    visibleA |= isA; visibleB |= isB; background |= empty;
                    if (scalar[pixel] != (empty ? 0u : uint.MaxValue)) throw new InvalidOperationException("R32Uint clear/resolve lost bits.");
                    uint[] expected = empty ? [0,0,0,0] : [uint.MaxValue,0x80000001u,0x01000001u,0xdeadbeefu];
                    for (var c = 0; c < 4; c++) if (exact[pixel*4+c] != expected[c]) throw new InvalidOperationException("Rgba32Uint clear/resolve lost bits.");
                }
                if (!visibleA || !visibleB || !background) throw new InvalidOperationException("Identity test did not cover both objects and background.");
                var visual = pipeline.ReadColorRgba8("Visual");
                for (var p = 0; p < visual.Length; p+=4) if (visual[p] != 0 || visual[p+1] != 255 || visual[p+3] != 255) throw new InvalidOperationException("Fragment ID load was not exact.");
                using var texture = pipeline.GetColorTexture("Scene",1);
                if (texture.ColorFormat != ForgeRenderTargetColorFormat.Rg32Uint) throw new InvalidOperationException("Texture format metadata is incorrect.");
            }
            using var exactInput = pipeline.GetColorTexture("Scene",3);
            CheckUnsignedProperty(context,window,compilerPath,exactInput,pipeline.ReadColorUint32("Scene",3));
        }
        CheckInstancing(context,window,compilerPath,samples);
        var retiredId = materialA.MaterialId; materialA.Dispose();
        if (context.TryGetMaterial(retiredId,out _)) throw new InvalidOperationException("Disposed material ID resolved as live.");
        using var replacement = context.CreateMaterial(compiler.Compile(shader,"Geometry"));
        if (replacement.MaterialId <= retiredId) throw new InvalidOperationException("Material ID was recycled.");
    }

    private static void CheckUnsignedProperty(ForgeContext context, ForgeWindow window, string compilerPath, ForgeTexture source, uint[] expected)
    {
        var shader = RuneShaderDefinition.Parse(""""
            Shader "UnsignedProperty"
            {
                Properties
                {
                    UIntTexture2D Exact = ""
                }
                RenderTarget "Output"
                {
                    ColorFormats Rgba32Uint
                    DepthFormat None
                    Storage On
                }
                Pass "Copy"
                {
                    Target "Output"
                    Draw Compute
                    Compute = """
                    void main(uint3 id : SV_DispatchThreadID) { RuneStore(id.xy,Exact.Load(int3(id.xy,0))); }
                    """
                }
            }
            """");
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        using var retained = source.Retain(); source.Dispose();
        using var floatParameters = new ForgeParameters([new(ShaderPropertyType.Texture2D,"FloatInput","white")]);
        try { floatParameters.SetTexture("FloatInput",retained); throw new InvalidOperationException("Unsigned texture accepted as Texture2D."); }
        catch (ArgumentException) { }
        foreach (var channels in new[] { 1,2,4 })
        {
            var format = channels == 1 ? ForgeRenderTargetColorFormat.R32Uint : channels == 2 ? ForgeRenderTargetColorFormat.Rg32Uint : ForgeRenderTargetColorFormat.Rgba32Uint;
            var editable = shader.ToEditable(shader.Name!);
            if (channels != 4) editable = editable.Replace("ColorFormats Rgba32Uint",$"ColorFormats {format}",StringComparison.Ordinal).Replace("Exact.Load(int3(id.xy,0))",$"Exact.Load(int3(id.xy,0)).{(channels == 1 ? "x" : "xy")}",StringComparison.Ordinal);
            using var program = context.CreateComputeProgram(compiler.CompileCompute(RuneShaderDefinition.Parse(editable),"Copy"));
            using var output = context.CreateRenderTarget(new(23,23) { Storage = true, ColorFormat = format, DepthFormat = ForgeRenderTargetDepthFormat.None });
            using var white = context.CreateTexture(1,1,[255,255,255,255],false);
            try { program.SetTexture("Exact",white); throw new InvalidOperationException("Float texture accepted as UIntTexture2D."); }
            catch (ArgumentException) { }
            using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No unsigned property frame.");
            try { frame.Dispatch(program,output,3,3); throw new InvalidOperationException("Unassigned UIntTexture2D was accepted."); }
            catch (InvalidOperationException error) when (error.Message.Contains("not loaded",StringComparison.Ordinal)) { }
            program.SetTexture("Exact",retained);
            frame.Dispatch(program,output,3,3); program.SetTexture("Exact",null); program.Dispose(); frame.Present();
            var values = output.ReadColorUint32();
            for (var pixel = 0; pixel < 23*23; pixel++)
                for (var c = 0; c < channels; c++) if (values[pixel*channels+c] != expected[pixel*4+c]) throw new InvalidOperationException("UIntTexture2D or its queued snapshot lost integer bits.");
        }
    }

    private static void CheckInstancing(ForgeContext context, ForgeWindow window, string compilerPath, uint samples)
    {
        var shader = RuneShaderDefinition.Parse(""""
            Shader "InstancedIdentity"
            {
                Properties
                {
                    UInt LeftId = 0
                }
                Pass "Draw"
                {
                    ColorAttachments 1
                    DepthTest Off
                    DepthWrite Off
                    Vertex = """
                    struct Output { float4 position : SV_Position; nointerpolation uint objectId : TEXCOORD0; };
                    Output main(float3 p : POSITION, [[vk::location(9)]] uint objectId : TEXCOORD7)
                    {
                        Output o; o.position = float4(p.x*0.5+(objectId == LeftId ? -0.5 : 0.5),p.y,0,1);
                        o.objectId = RuneObjectId(objectId); return o;
                    }
                    """
                    Fragment = """
                    uint2 main(nointerpolation uint objectId : TEXCOORD0) : SV_Target { return uint2(objectId,RuneMaterialId()); }
                    """
                }
            }
            """");
        var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(compilerPath);
        var description = compiler.Compile(shader);
        using var material = context.CreateMaterial(description with { Options = (description.Options ?? new()) with { Instanced = true, Samples = samples } });
        using var white = context.CreateTexture(1,1,[255,255,255,255],false); material.SetTexture(white);
        using var mesh = context.CreateMesh([
            new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)), new ForgeVertex(new(1,-1,0),new(1,0),new(0,0,1)), new ForgeVertex(new(-1,1,0),new(0,1),new(0,0,1))],[0u,1u,2u]);
        var entity = Guid.NewGuid(); var a = context.ObjectIds.GetOrCreate(entity,0,ForgeObjectIdMode.EntityMesh); var b = context.ObjectIds.GetOrCreate(entity,1,ForgeObjectIdMode.EntityMesh);
        material.SetUInt("LeftId",a);
        using var instances = context.CreateInstanceBuffer([
            new ForgeInstance(FMatrix4x4.Identity,new FVector4(1,1,1,1),ForgeUvTransform.Identity) { ObjectId = a },
            new ForgeInstance(FMatrix4x4.Identity,new FVector4(1,1,1,1),ForgeUvTransform.Identity) { ObjectId = b }]);
        using var target = context.CreateRenderTarget(new(17,17) { ColorFormat = ForgeRenderTargetColorFormat.Rg32Uint, DepthFormat = ForgeRenderTargetDepthFormat.None, Samples = samples });
        using var frame = window.BeginFrame() ?? throw new InvalidOperationException("No instanced identity frame.");
        frame.BeginPass(target); frame.DrawInstanced(mesh,material,instances); frame.EndPass(); frame.Present();
        var values = target.ReadColorUint32();
        var seenA = false; var seenB = false;
        for (var index = 0; index < values.Length; index += 2)
        {
            var objectId = values[index]; var materialId = values[index+1];
            if (objectId == 0) { if (materialId != 0) throw new InvalidOperationException("Instanced background IDs differ."); continue; }
            if ((objectId != a && objectId != b) || materialId != material.MaterialId) throw new InvalidOperationException("Per-instance identity was not preserved.");
            seenA |= objectId == a; seenB |= objectId == b;
        }
        if (!seenA || !seenB) throw new InvalidOperationException("Instance buffer did not preserve both Object IDs.");
    }
}
