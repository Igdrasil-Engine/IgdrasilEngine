using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Owns materials/targets and queues an entire shader's pass schedule. Dispose on the creating rendering thread.</summary>
public sealed class ForgeRenderPipeline : IDisposable
{
    private readonly ForgeContext _context;
    private readonly Dictionary<string,ForgeMaterial> _materials = new(StringComparer.Ordinal);
    private readonly Dictionary<string,ForgeComputeProgram> _computePrograms = new(StringComparer.Ordinal);
    private Dictionary<string,ForgeRenderTarget> _targets = new(StringComparer.Ordinal);
    private Dictionary<(string,uint),ForgeTexture> _colors = [];
    private Dictionary<string,ForgeTexture> _depths = new(StringComparer.Ordinal);
    private ForgeMesh? _fullscreen;
    private ForgeTexture? _white;
    private uint _width, _height;
    private long _appliedVersion;
    /// <summary>Shared defaults; changes apply to all passes at the next Execute.</summary>
    public ForgeParameters Parameters { get; }
    /// <summary>Returns a pass-specific parameter collection for overrides.</summary>
    public ForgeParameters GetParameters(string passName)
    { Check(); return _materials.TryGetValue(passName,out var material) ? material.Parameters : _computePrograms.TryGetValue(passName,out var program) ? program.Parameters : throw new KeyNotFoundException($"Unknown pass {passName}."); }
    /// <summary>Copies changed shared values to all passes. Call before setting pass overrides; Execute also calls this automatically.</summary>
    public void ApplyParameters()
    {
        Check();
        if (_executing) throw new InvalidOperationException("Cannot apply shared parameters during execution.");
        if (_appliedVersion == Parameters.Version) return;
        foreach (var material in _materials.Values) material.Parameters.CopyFrom(Parameters);
        foreach (var program in _computePrograms.Values) program.Parameters.CopyFrom(Parameters);
        _appliedVersion = Parameters.Version;
    }
    private bool _executing, _disposed;
    /// <summary>Validated pass schedule and target declarations.</summary>
    public ForgeRenderPipelinePlan Plan { get; }

    internal ForgeRenderPipeline(ForgeContext context, IShaderDefinitionSource definition, ForgeMaterialCompiler compiler)
    {
        _context = context; context.CheckUsable(); Plan = new ForgeRenderPipelinePlan(definition);
        Parameters = new ForgeParameters(new ForgeParameterLayout(definition.Properties),() => { Check(); if (_executing) throw new InvalidOperationException("Set shared parameters before Execute; use pass parameters inside callbacks."); },texture => { texture.CheckUsable(); if (!ReferenceEquals(texture.Context,_context)) throw new ArgumentException("Texture belongs to another context."); },context.CheckThread);
        // Compile all stages before creating any GPU resources.
        var compiled = Plan.Passes.Where(pass => pass.Execution?.Draw != ShaderPassDrawMode.Compute).Select(pass => (Pass: pass, Material: compiler.Compile(definition,pass.Name))).ToArray();
        var compute = Plan.Passes.Where(pass => pass.Execution?.Draw == ShaderPassDrawMode.Compute).Select(pass => (Pass: pass, Program: compiler.CompileCompute(definition,pass.Name!))).ToArray();
        try
        {
            foreach (var item in compiled) _materials.Add(item.Pass.Name!,context.CreateMaterial(item.Material));
            foreach (var item in compute) _computePrograms.Add(item.Pass.Name!,context.CreateComputeProgram(item.Program));
            _white = context.CreateTexture(1,1,[255,255,255,255],false);
            if (Plan.Passes.Any(pass => pass.Execution?.Draw == ShaderPassDrawMode.Fullscreen))
                _fullscreen = context.CreateMesh([
                    new ForgeVertex(new(-1,-1,0),new(0,0),new(0,0,1)),
                    new ForgeVertex(new(3,-1,0),new(2,0),new(0,0,1)),
                    new ForgeVertex(new(-1,3,0),new(0,2),new(0,0,1))], [0u,1u,2u]);
        }
        catch { Dispose(); throw; }
    }

    /// <summary>Queues all passes, binds inputs and draws fullscreen stages. The caller presents the frame afterwards.</summary>
    /// <param name="frame">An acquired frame from the same context, outside an explicit pass.</param>
    /// <param name="width">Positive viewport width used by relative targets.</param>
    /// <param name="height">Positive viewport height used by relative targets.</param>
    /// <param name="drawScene">Called for every Scene pass; only queue scene draws and material updates.</param>
    /// <param name="texture">Default color input for passes without InputColor; white when omitted.</param>
    /// <param name="view">Camera/clear color; default ForgeView when omitted.</param>
    /// <exception cref="InvalidOperationException">Execution is recursive or the required scene callback is absent.</exception>
    public void Execute(ForgeFrame frame, uint width, uint height, Action<ForgePassContext>? drawScene = null, ForgeTexture? texture = null, ForgeView? view = null)
    {
        Check(); ArgumentNullException.ThrowIfNull(frame); frame.CheckUsable();
        if (!ReferenceEquals(frame.Context,_context)) throw new ArgumentException("Frame belongs to a different Forge context.");
        if (_executing) throw new InvalidOperationException("Render pipeline execution cannot be recursive.");
        if (drawScene is null && Plan.Passes.Any(pass => (pass.Execution?.Draw ?? ShaderPassDrawMode.Scene) == ShaderPassDrawMode.Scene))
            throw new InvalidOperationException("A Scene pass requires a drawing callback.");
        if (texture is not null) { texture.CheckUsable(); if (!ReferenceEquals(texture.Context,_context)) throw new ArgumentException("Default texture belongs to a different context."); }
        ApplyParameters();
        Resize(width,height);
        var started = false; var previousObjectId = frame.ObjectId; _executing = true;
        try
        {
            foreach (var pass in Plan.Passes)
            {
                frame.SetObjectId(0);
                var execution = pass.Execution ?? new ShaderPassExecution();
                frame.SetView(view ?? new ForgeView());
                if (execution.Draw == ShaderPassDrawMode.Compute)
                {
                    var target = _targets[execution.Target];
                    static uint Groups(uint size, uint threads) => checked((uint)(((ulong)size + threads - 1) / threads));
                    frame.Dispatch(_computePrograms[pass.Name!],target,
                        execution.DispatchAuto ? Groups(target.Options.Width,execution.ThreadsX) : execution.GroupsX,
                        execution.DispatchAuto ? Groups(target.Options.Height,execution.ThreadsY) : execution.GroupsY,
                        execution.DispatchAuto ? 1u : execution.GroupsZ,execution.OutputColorIndex,
                        execution.InputColor is null ? texture ?? _white! : _colors[(execution.InputColor,execution.InputColorIndex)],
                        execution.InputDepth is null ? null : _depths[execution.InputDepth],
                        execution.InputIds is null ? null : _colors[(execution.InputIds,execution.InputIdsIndex)]);
                    started = true; continue;
                }
                var material = _materials[pass.Name!];
                material.SetTexture(execution.InputColor is null ? texture ?? _white! : _colors[(execution.InputColor,execution.InputColorIndex)]);
                if (execution.InputDepth is not null) material.SetDepthTexture(_depths[execution.InputDepth]);
                if (execution.InputIds is not null) material.SetIdTexture(_colors[(execution.InputIds,execution.InputIdsIndex)]);
                frame.BeginPass(execution.Target == "Window" ? null : _targets[execution.Target],execution.ToPassOptions()); started = true;
                if (execution.Draw == ShaderPassDrawMode.Fullscreen) frame.Draw(_fullscreen!,material);
                else drawScene!(new ForgePassContext(pass.Name!,frame,material));
                frame.EndPass();
            }
        }
        catch { if (started && !frame.IsDisposed) frame.Cancel(); throw; }
        finally { _executing = false; if (!frame.IsDisposed) frame.SetObjectId(previousObjectId); }
    }

    /// <summary>Returns a separately owned color/resolve texture for inspection or later manual passes.</summary>
    /// <param name="name">Declared target name, after the first Execute.</param>
    /// <param name="index">Color attachment index.</param>
    /// <returns>A caller-disposable texture; re-fetch after a viewport resize.</returns>
    public ForgeTexture GetColorTexture(string name, uint index = 0) { Check(); return _targets[name].GetColorTexture(index); }

    /// <summary>Returns a separately owned depth/resolve texture.</summary>
    /// <param name="name">Declared target name, after the first Execute.</param>
    /// <returns>A caller-disposable texture; re-fetch after a viewport resize.</returns>
    public ForgeTexture GetDepthTexture(string name) { Check(); return _targets[name].GetDepthTexture(); }

    /// <summary>Waits for GPU work and reads one declared RGBA8 output after presenting.</summary>
    /// <param name="name">Declared target name.</param>
    /// <param name="index">Color attachment index.</param>
    /// <returns>Stored RGBA8 pixels.</returns>
    public byte[] ReadColorRgba8(string name, uint index = 0) { Check(); return _targets[name].ReadColorRgba8(index); }

    /// <summary>Reads exact uint texels of a named integer attachment after presentation.</summary>
    public uint[] ReadColorUint32(string name, uint index = 0) { Check(); return _targets[name].ReadColorUint32(index); }

    private void Resize(uint width, uint height)
    {
        if (width == 0 || height == 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (_width == width && _height == height) return;
        var replacements = new Dictionary<string,ForgeRenderTarget>(StringComparer.Ordinal);
        var colors = new Dictionary<(string,uint),ForgeTexture>();
        var depths = new Dictionary<string,ForgeTexture>(StringComparer.Ordinal);
        try
        {
            foreach (var target in Plan.RenderTargets) replacements.Add(target.Name,_context.CreateRenderTarget(target.GetOptions(width,height)));
            foreach (var pass in Plan.Passes)
            {
                var execution = pass.Execution;
                if (execution?.InputColor is not null && !colors.ContainsKey((execution.InputColor,execution.InputColorIndex)))
                    colors.Add((execution.InputColor,execution.InputColorIndex),replacements[execution.InputColor].GetColorTexture(execution.InputColorIndex));
                if (execution?.InputIds is not null && !colors.ContainsKey((execution.InputIds,execution.InputIdsIndex)))
                    colors.Add((execution.InputIds,execution.InputIdsIndex),replacements[execution.InputIds].GetColorTexture(execution.InputIdsIndex));
                if (execution?.InputDepth is not null && !depths.ContainsKey(execution.InputDepth))
                    depths.Add(execution.InputDepth,replacements[execution.InputDepth].GetDepthTexture());
            }
        }
        catch
        {
            foreach (var texture in colors.Values) texture.Dispose(); foreach (var texture in depths.Values) texture.Dispose();
            foreach (var target in replacements.Values) target.Dispose(); throw;
        }
        ReleaseTargets(); _targets = replacements; _colors = colors; _depths = depths; _width = width; _height = height;
    }

    private void Check() { _context.CheckUsable(); ObjectDisposedException.ThrowIf(_disposed,this); }
    private void ReleaseTargets()
    {
        foreach (var texture in _colors.Values) texture.Dispose(); _colors.Clear();
        foreach (var texture in _depths.Values) texture.Dispose(); _depths.Clear();
        foreach (var target in _targets.Values) target.Dispose(); _targets.Clear();
    }
    /// <summary>Releases owned handles; previously queued GPU frames retain their resource snapshots.</summary>
    public void Dispose()
    {
        if (_disposed) return; _context.CheckThread();
        if (_executing) throw new InvalidOperationException("Cannot dispose a pipeline during its execution.");
        Parameters.Dispose(); ReleaseTargets(); foreach (var material in _materials.Values) material.Dispose(); _materials.Clear();
        foreach (var program in _computePrograms.Values) program.Dispose(); _computePrograms.Clear();
        _fullscreen?.Dispose(); _white?.Dispose(); _disposed = true;
    }
}
