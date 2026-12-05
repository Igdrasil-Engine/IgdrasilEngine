namespace IgdrasilEngine.Engine.Bifrost.Enums;

/// <summary>Comparison used by depth and stencil tests.</summary>
public enum CompareOperation
{
    /// <summary>Always fails.</summary>
    Never,
    /// <summary>Incoming value is less.</summary>
    Less,
    /// <summary>Values are equal.</summary>
    Equal,
    /// <summary>Incoming value is less or equal.</summary>
    LessOrEqual,
    /// <summary>Incoming value is greater.</summary>
    Greater,
    /// <summary>Values differ.</summary>
    NotEqual,
    /// <summary>Incoming value is greater or equal.</summary>
    GreaterOrEqual,
    /// <summary>Always passes.</summary>
    Always
}
