namespace GuidingTurtle.Models.Code;

/// <summary>
/// Представляет XML-документацию элемента кода
/// </summary>
public class Summary
{
    /// <summary>
    /// Описание элемента
    /// </summary>
    public required string Description { get; set; }
    /// <summary>
    /// Описания параметров метода
    /// </summary>
    public IReadOnlyDictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
    /// <summary>
    /// Описания параметров типа метода
    /// </summary>
    public IReadOnlyDictionary<string, string> TypeParameters { get; set; } = new Dictionary<string, string>();
    /// <summary>
    /// Описание возвращаемого значения
    /// </summary>
    public string? Returns { get; set; }
}