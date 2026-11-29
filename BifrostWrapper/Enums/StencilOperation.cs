namespace IgdrasilEngine.Engine.Bifrost.Enums;

/// <summary>Operation applied to the stored stencil value.</summary>
public enum StencilOperation
{
    /// <summary>Preserves the stored value.</summary>
    Keep,
    /// <summary>Writes zero.</summary>
    Zero,
    /// <summary>Writes the reference value.</summary>
    Replace,
    /// <summary>Increments with saturation.</summary>
    IncrementClamp,
    /// <summary>Decrements with saturation.</summary>
    DecrementClamp,
    /// <summary>Inverts all bits.</summary>
    Invert,
    /// <summary>Increments with wraparound.</summary>
    IncrementWrap,
    /// <summary>Decrements with wraparound.</summary>
    DecrementWrap
}
