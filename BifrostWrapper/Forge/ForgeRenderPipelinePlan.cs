using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Validated, GPU-independent schedule for graphics and compute passes in a shader.</summary>
public sealed class ForgeRenderPipelinePlan
{
    /// <summary>Targets declared by the shader.</summary>
    public IReadOnlyList<ShaderRenderTargetDefinition> RenderTargets { get; }
    /// <summary>Passes sorted by Order, then declaration order.</summary>
    public IReadOnlyList<ShaderPassDefinition> Passes { get; }

    /// <summary>Validates references, layouts, feedback and read/load-before-store without creating GPU resources.</summary>
    /// <param name="definition">Editable or precompiled shader definition.</param>
    /// <exception cref="ArgumentException">The schedule cannot be executed as declared.</exception>
    public ForgeRenderPipelinePlan(IShaderDefinitionSource definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var targets = new Dictionary<string,ShaderRenderTargetDefinition>(StringComparer.Ordinal);
        foreach (var target in definition.RenderTargets)
        {
            target.GetOptions(1,1);
            if (!targets.TryAdd(target.Name,target)) throw new ArgumentException($"Duplicate render target '{target.Name}'.");
        }
        RenderTargets = Array.AsReadOnly(targets.Values.ToArray());
        Passes = Array.AsReadOnly(definition.Passes.OrderBy(pass => pass.Execution?.Order ?? 0).ToArray());
        if (Passes.Count == 0 || Passes.Count > 1024) throw new ArgumentException("Automatic pipelines require 1..1024 passes.");
        var names = new HashSet<string>(StringComparer.Ordinal);
        var available = new Dictionary<string,(bool Color,bool Depth,bool Stencil)>(StringComparer.Ordinal);
        var storedColors = new HashSet<(string,uint)>();
        ShaderRenderTargetDefinition Find(string name) => targets.TryGetValue(name,out var target) ? target : throw new ArgumentException($"Unknown input render target '{name}'.");
        foreach (var pass in Passes)
        {
            if (string.IsNullOrWhiteSpace(pass.Name) || pass.Name.Contains('"') || pass.Name.Contains('\n') || pass.Name.Contains('\r') || !names.Add(pass.Name))
                throw new ArgumentException("Automatic pipelines require unique, nonempty, single-line pass names.");
            var execution = pass.Execution ?? new ShaderPassExecution();
            execution.ToPassOptions().Validate();
            if (!Enum.IsDefined(execution.Draw)) throw new ArgumentException($"Invalid draw mode in '{pass.Name}'.");
            var target = execution.Target == "Window" ? null : Find(execution.Target);
            var compute = execution.Draw == ShaderPassDrawMode.Compute;
            if (compute)
            {
                if (pass.Stages.Count != 1 || pass.Stages[0].Type != ShaderType.ComputeShader) throw new ArgumentException($"Pass '{pass.Name}' requires one Compute stage.");
                if (target is null || !target.Storage || execution.OutputColorIndex >= target.ColorFormats.Count) throw new ArgumentException($"Pass '{pass.Name}' requires a storage output attachment.");
                if (pass.RenderState is not null) throw new ArgumentException("Graphics depth/stencil state is not supported on Compute passes.");
                if (execution.ThreadsX == 0 || execution.ThreadsY == 0 || execution.ThreadsZ == 0 || execution.ThreadsX > 1024 || execution.ThreadsY > 1024 || execution.ThreadsZ > 1024 ||
                    (ulong)execution.ThreadsX * execution.ThreadsY * execution.ThreadsZ > 1024 || (execution.DispatchAuto && execution.ThreadsZ != 1) ||
                    execution.GroupsX == 0 || execution.GroupsY == 0 || execution.GroupsZ == 0)
                    throw new ArgumentException("Compute Threads/Dispatch dimensions are invalid.");
                if (execution.ColorLoad != ForgeAttachmentLoadOperation.Clear || execution.DepthLoad != ForgeAttachmentLoadOperation.Clear || execution.StencilLoad != ForgeAttachmentLoadOperation.Clear ||
                    execution.ColorStore != ForgeAttachmentStoreOperation.Store || execution.DepthStore != ForgeAttachmentStoreOperation.Store || execution.StencilStore != ForgeAttachmentStoreOperation.Store)
                    throw new ArgumentException("Compute passes use storage writes instead of graphics load/store operations.");
            }
            else if (pass.Stages.Any(stage => stage.Type == ShaderType.ComputeShader)) throw new ArgumentException("Compute stages require Draw Compute.");
            var colorCount = target?.ColorFormats.Count ?? 1;
            var depthFormat = target?.DepthFormat ?? ForgeRenderTargetDepthFormat.Depth32FloatStencil8;
            var hasDepth = depthFormat != ForgeRenderTargetDepthFormat.None;
            var hasStencil = depthFormat is ForgeRenderTargetDepthFormat.Depth24Stencil8 or ForgeRenderTargetDepthFormat.Depth32FloatStencil8;
            var state = pass.RenderState ?? new ShaderRenderState(); state.Validate();
            if (!compute && ((state.ColorAttachmentCount != 0 && state.ColorAttachmentCount != colorCount) || (state.Samples != 0 && state.Samples != (target?.Samples ?? 1))))
                throw new ArgumentException($"Pass '{pass.Name}' ColorAttachments/Samples do not match target '{execution.Target}'.");
            if (!compute && (((state.DepthTest || state.DepthWrite) && !hasDepth) || (state.StencilTest && !hasStencil)))
                throw new ArgumentException($"Pass '{pass.Name}' depth/stencil state requires a matching attachment.");
            if (state.UsesDepthTexture && execution.InputDepth is null)
                throw new ArgumentException($"Pass '{pass.Name}' requires InputDepth.");
            if (execution.InputColor is null && execution.InputColorIndex != 0)
                throw new ArgumentException($"Pass '{pass.Name}' has a color index without InputColor.");
            if (execution.InputColor is not null)
            {
                var input = Find(execution.InputColor);
                if (execution.InputColorIndex < input.ColorFormats.Count && input.ColorFormats[(int)execution.InputColorIndex] is ForgeRenderTargetColorFormat.R32Uint or ForgeRenderTargetColorFormat.Rg32Uint or ForgeRenderTargetColorFormat.Rgba32Uint) throw new ArgumentException("Use InputIds or UIntTexture2D for unsigned inputs.");
                if (execution.InputColorIndex >= input.ColorFormats.Count) throw new ArgumentException($"InputColor index is out of range in '{pass.Name}'.");
                if (input.Name == execution.Target && (!compute || execution.InputColorIndex == execution.OutputColorIndex)) throw new ArgumentException($"Pass '{pass.Name}' cannot sample its own output.");
                if (!storedColors.Contains((input.Name,execution.InputColorIndex))) throw new ArgumentException($"InputColor '{input.Name}' must be stored earlier in this execution.");
            }
            if (execution.InputIds is not null)
            {
                var input = Find(execution.InputIds);
                if (execution.InputIdsIndex >= input.ColorFormats.Count || input.ColorFormats[(int)execution.InputIdsIndex] is not (ForgeRenderTargetColorFormat.Rg32Uint or ForgeRenderTargetColorFormat.Rgba32Uint))
                    throw new ArgumentException("InputIds requires a valid Rg32Uint/Rgba32Uint attachment.");
                if (!storedColors.Contains((execution.InputIds,execution.InputIdsIndex))) throw new ArgumentException("InputIds must be stored earlier.");
                if (execution.InputIds == execution.Target && (!compute || execution.InputIdsIndex == execution.OutputColorIndex)) throw new ArgumentException("InputIds cannot read its own output.");
            }
            else if (execution.InputIdsIndex != 0) throw new ArgumentException("ID attachment index requires InputIds.");
            if (execution.InputDepth is not null)
            {
                var input = Find(execution.InputDepth);
                if (input.DepthFormat == ForgeRenderTargetDepthFormat.None) throw new ArgumentException($"InputDepth '{input.Name}' has no depth attachment.");
                if (input.Name == execution.Target && !compute) throw new ArgumentException($"Pass '{pass.Name}' cannot sample its own target.");
                if (!available.GetValueOrDefault(input.Name).Depth) throw new ArgumentException($"InputDepth '{input.Name}' must be stored earlier in this execution.");
            }
            if (compute) { storedColors.Add((execution.Target,execution.OutputColorIndex)); continue; }
            var history = available.GetValueOrDefault(execution.Target);
            if ((colorCount > 0 && execution.ColorLoad == ForgeAttachmentLoadOperation.Load && Enumerable.Range(0,colorCount).Any(index => !storedColors.Contains((execution.Target,(uint)index)))) ||
                (hasDepth && execution.DepthLoad == ForgeAttachmentLoadOperation.Load && !history.Depth) ||
                (hasStencil && execution.StencilLoad == ForgeAttachmentLoadOperation.Load && !history.Stencil))
                throw new ArgumentException($"Pass '{pass.Name}' cannot Load contents before an earlier Store in this execution.");
            available[execution.Target] = (colorCount > 0 && execution.ColorStore == ForgeAttachmentStoreOperation.Store,
                hasDepth && execution.DepthStore == ForgeAttachmentStoreOperation.Store, hasStencil && execution.StencilStore == ForgeAttachmentStoreOperation.Store);
            for (uint index = 0; index < colorCount; index++)
                if (execution.ColorStore == ForgeAttachmentStoreOperation.Store) storedColors.Add((execution.Target,index)); else storedColors.Remove((execution.Target,index));
        }
    }
}
