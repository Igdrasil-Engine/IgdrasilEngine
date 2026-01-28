namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Параметры сборки OpenCL программы
/// </summary>
public class ProgramBuildOptions
{
    /// <summary>
    /// Строка опций для компилятора OpenCL (например, "-D USE_FAST_MATH -cl-std=CL2.0")
    /// </summary>
    public string Options { get; set; } = "";

    /// <summary>
    /// Добавляет флаг препроцессора
    /// </summary>
    public ProgramBuildOptions DefineSymbol(string symbol, string? value = null)
    {
        var flag = value == null ? $"-D {symbol}" : $"-D {symbol}={value}";
        Options += (string.IsNullOrEmpty(Options) ? "" : " ") + flag;
        return this;
    }

    /// <summary>
    /// Добавляет флаг оптимизации
    /// </summary>
    public ProgramBuildOptions EnableFastMath(bool enable = true)
    {
        if (enable && !Options.Contains("-cl-fast-relaxed-math"))
            Options += (string.IsNullOrEmpty(Options) ? "" : " ") + "-cl-fast-relaxed-math";
        return this;
    }

    /// <summary>
    /// Добавляет стандарт OpenCL
    /// </summary>
    public ProgramBuildOptions SetStandard(string standard)
    {
        // Убираем старый стандарт, если есть
        var trimmed = System.Text.RegularExpressions.Regex.Replace(Options, @"-cl-std=CL\S+", "").Trim();
        Options = trimmed + (string.IsNullOrEmpty(trimmed) ? "" : " ") + $"-cl-std={standard}";
        return this;
    }

    /// <summary>
    /// Добавляет произвольную опцию
    /// </summary>
    public ProgramBuildOptions AddOption(string option)
    {
        Options += (string.IsNullOrEmpty(Options) ? "" : " ") + option;
        return this;
    }

    public override string ToString() => Options;

    public static ProgramBuildOptions Default => new();
    
    public static ProgramBuildOptions FastMath => new ProgramBuildOptions().EnableFastMath();
    
    public static ProgramBuildOptions CL20 => new ProgramBuildOptions().SetStandard("CL2.0");
}
