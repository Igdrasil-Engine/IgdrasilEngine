namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Scene callback arguments for a single automatically scheduled pass. Queue draws without ending/presenting the frame.</summary>
public sealed class ForgePassContext
{
    /// <summary>Rune pass name.</summary>
    public string Name { get; }
    /// <summary>Frame with this pass already active.</summary>
    public ForgeFrame Frame { get; }
    /// <summary>Compiled pass material with declared target inputs already bound.</summary>
    public ForgeMaterial Material { get; }

    internal ForgePassContext(string name, ForgeFrame frame, ForgeMaterial material)
    { Name = name; Frame = frame; Material = material; }
}
