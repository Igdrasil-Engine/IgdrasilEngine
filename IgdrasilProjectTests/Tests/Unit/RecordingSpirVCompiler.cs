using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilProjectTests.Tests.Unit;

internal sealed class RecordingSpirVCompiler : IShaderCompiler
{
    internal static readonly byte[] Bytecode = [3, 2, 35, 7, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0];
    public List<ShaderCompilationRequest> Requests { get; } = [];
    public string Name => "Test SPIR-V compiler";
    public string BackendName => "Vulkan";
    public int Priority => 1;
    public bool CanCompile(ShaderCompilationRequest request) => true;
    public ShaderCompilationResult Compile(ShaderCompilationRequest request)
    {
        Requests.Add(request);
        return new ShaderCompilationResult(Name, request.Target,
            [new CompiledShaderArtifact(request.Stage.Type, ShaderArtifactFormat.SpirV, Bytecode, request.EntryPoint, BackendName, Name, null)]);
    }
}
