using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Forge;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>Serializable named render target. Zero dimensions use the scaled Execute viewport.</summary>
public sealed class ShaderRenderTargetDefinition : IEquatable<ShaderRenderTargetDefinition>
{
    [SerializableField] private readonly List<ForgeRenderTargetColorFormat> _colors = [];
    /// <summary>Unique target name; Window is reserved.</summary>
    [SerializableField] public string Name { get; private set; } = "";
    /// <summary>Ordered color attachment formats.</summary>
    public IReadOnlyList<ForgeRenderTargetColorFormat> ColorFormats => _colors.AsReadOnly();
    /// <summary>Depth/stencil format.</summary>
    [SerializableField] public ForgeRenderTargetDepthFormat DepthFormat { get; private set; }
    /// <summary>Samples per pixel.</summary>
    [SerializableField] public uint Samples { get; private set; } = 1;
    /// <summary>Fixed width, or zero for viewport sizing.</summary>
    [SerializableField] public uint Width { get; private set; }
    /// <summary>Fixed height, or zero for viewport sizing.</summary>
    [SerializableField] public uint Height { get; private set; }
    /// <summary>Viewport multiplier, ignored for fixed dimensions.</summary>
    [SerializableField] public float Scale { get; private set; } = 1;
    /// <summary>Enables compute writes to single-sample color attachments.</summary>
    [SerializableField] public bool Storage { get; private set; }

    private ShaderRenderTargetDefinition() { }

    /// <summary>Creates a non-storage target using the original constructor contract.</summary>
    /// <param name="name">Target name.</param>
    /// <param name="colors">Color formats.</param>
    /// <param name="depthFormat">Depth format.</param>
    /// <param name="samples">Samples per pixel.</param>
    /// <param name="width">Fixed width or zero.</param>
    /// <param name="height">Fixed height or zero.</param>
    /// <param name="scale">Relative scale.</param>
    public ShaderRenderTargetDefinition(string name, IEnumerable<ForgeRenderTargetColorFormat> colors,
        ForgeRenderTargetDepthFormat depthFormat, uint samples, uint width, uint height, float scale)
        : this(name,colors,depthFormat,samples,width,height,scale,false) { }

    /// <summary>Describes a named target without allocating GPU resources.</summary>
    /// <param name="name">Unique identifier.</param>
    /// <param name="colors">Ordered color formats; empty for depth-only.</param>
    /// <param name="depthFormat">Depth/stencil format.</param>
    /// <param name="samples">Samples per pixel.</param>
    /// <param name="width">Fixed width, or zero.</param>
    /// <param name="height">Fixed height, or zero.</param>
    /// <param name="scale">Relative viewport scale.</param>
    /// <param name="storage">Enables compute output.</param>
    public ShaderRenderTargetDefinition(string name, IEnumerable<ForgeRenderTargetColorFormat> colors,
        ForgeRenderTargetDepthFormat depthFormat = ForgeRenderTargetDepthFormat.Depth32FloatStencil8,
        uint samples = 1, uint width = 0, uint height = 0, float scale = 1, bool storage = false)
    {
        Name = name; _colors = colors.ToList(); DepthFormat = depthFormat;
        Samples = samples; Width = width; Height = height; Scale = scale;
        Storage = storage;
        GetOptions(1,1).Validate();
    }

    /// <summary>Resolves relative sizes and validates the target, including deserialized metadata.</summary>
    /// <param name="viewportWidth">Positive viewport width.</param>
    /// <param name="viewportHeight">Positive viewport height.</param>
    /// <returns>Immutable GPU target options.</returns>
    public ForgeRenderTargetOptions GetOptions(uint viewportWidth, uint viewportHeight)
    {
        if (string.IsNullOrWhiteSpace(Name) || Name == "Window" || Name.Contains('"') || Name.Contains('\n') || Name.Contains('\r'))
            throw new ArgumentException("Target names must be nonempty, single-line and different from Window.");
        if ((Width == 0) != (Height == 0) || !float.IsFinite(Scale) || Scale <= 0 || viewportWidth == 0 || viewportHeight == 0)
            throw new ArgumentException("Target sizing requires positive viewport/scale or a positive fixed width and height.");
        uint Dimension(uint value) => checked((uint)Math.Max(1, Math.Floor(value * (double)Scale)));
        var options = new ForgeRenderTargetOptions(Width == 0 ? Dimension(viewportWidth) : Width, Height == 0 ? Dimension(viewportHeight) : Height)
        { ColorFormats = _colors.ToArray(), DepthFormat = DepthFormat, Samples = Samples, Storage = Storage };
        options.Validate(); return options;
    }

    /// <inheritdoc />
    public bool Equals(ShaderRenderTargetDefinition? other) => other is not null && Name == other.Name && Width == other.Width && Height == other.Height
        && Scale == other.Scale && Storage == other.Storage && DepthFormat == other.DepthFormat && Samples == other.Samples && _colors.SequenceEqual(other._colors);
    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ShaderRenderTargetDefinition other && Equals(other);
    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode(); hash.Add(Name); hash.Add(Width); hash.Add(Height); hash.Add(Scale); hash.Add(DepthFormat); hash.Add(Samples);
        hash.Add(Storage);
        foreach (var color in _colors) hash.Add(color); return hash.ToHashCode();
    }
}
