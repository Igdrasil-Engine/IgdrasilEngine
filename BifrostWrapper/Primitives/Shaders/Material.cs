using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

/// <summary>
/// Материал для рендеринга. Автоматически получает uniforms из шейдера.
/// </summary>
[Serializable]
public class Material
{
    // Встроенные имена uniforms, которые не нужно инициализировать из шейдера
    private static readonly string[] BaseUniformNames = 
    [
        "world_to_view", "view_to_world", "view_to_screen", "screen_to_view",
        "object_to_world", "world_to_object", "screen_size"
    ];
    /// <summary>
    /// Имя шейдера материала.
    /// </summary>
    [SerializableField, ShowInInspector] 
    public string ShaderName { get; private set; }

    /// <summary>
    /// Свойства материала (uniforms).
    /// </summary>
    [SerializableField, ShowInInspector] 
    public Dictionary<string, object?> Properties { get; private set; }

    // Кеш информации о uniforms из шейдера
    private Dictionary<string, UniformInfo>? _shaderUniformsCache;
    
    private Material() { }

    /// <summary>
    /// Создать материал с указанным шейдером.
    /// Автоматически инициализирует uniforms из шейдера.
    /// </summary>
    public Material(string shaderName)
    {
        ShaderName = shaderName;
        Properties = [];
    }

    /// <summary>
    /// Инициализировать свойства материала на основе uniforms в шейдере.
    /// Игнорирует встроенные uniforms (world_to_view и т.д.).
    /// </summary>
    public void InitializeFromShader()
    {
        var existingValues = new Dictionary<string, object?>(Properties);
        Properties.Clear();

        if (ShaderDefinitionRegistry.TryGet(ShaderName, out var definition) && definition != null)
        {
            foreach (var property in definition.Properties)
                Properties[property.Name] = existingValues.TryGetValue(property.Name, out var value)
                    ? value
                    : property.CreateDefaultValue();

            foreach (var (name, value) in existingValues.Where(pair => !Properties.ContainsKey(pair.Key)))
                Properties[name] = value;

            if (Properties.Count > 0)
                return;
        }

        var shader = GetShader();
        if (shader == null) return;

        var uniformsInfo = shader.GetUniformsInfo();

        foreach (var (name, info) in uniformsInfo)
        {
            // Пропускаем встроенные uniforms и семплеры
            if (BaseUniformNames.Contains(name) || info.IsSampler)
                continue;

            // Инициализируем значения по умолчанию, если их ещё нет
            if (!Properties.ContainsKey(name))
            {
                Properties[name] = existingValues.TryGetValue(name, out var value)
                    ? value
                    : GetDefaultValue(info);
            }
        }
    }

    /// <summary>
    /// Получить шейдер из буфера контекста.
    /// </summary>
    private IShader? GetShader()
    {
        // var buffer = Igdrasil.Context?.GetShaderBuffer();
        // if (buffer == null || !buffer.Contains(ShaderName))
            return null;
        // return buffer[ShaderName];
    }

    /// <summary>
    /// Получить значение по умолчанию для типа uniform.
    /// </summary>
    private static object? GetDefaultValue(UniformInfo info) => info.Type switch
    {
        GraphicsType.Int => 0,
        GraphicsType.UnsignedInt => 0u,
        GraphicsType.Float => 0f,
        GraphicsType.Double => 0d,

        GraphicsType.DoubleVector2 => DVector2.One,
        GraphicsType.FloatVector2 => FVector2.One,
        GraphicsType.IntVector2 => IVector2.Zero,
        
        GraphicsType.DoubleVector3 => DVector3.One,
        GraphicsType.FloatVector3 => FVector3.One,
        GraphicsType.IntVector3 => IVector3.Zero,
        
        GraphicsType.DoubleVector4 => DVector4.One,
        GraphicsType.FloatVector4 => FVector4.One,
        GraphicsType.IntVector4 => IVector4.Zero,

        GraphicsType.FloatMatrix2X2 => FMatrix2x2.Identity,
        GraphicsType.FloatMatrix2X3 => default(FMatrix2x3),
        GraphicsType.FloatMatrix2X4 => default(FMatrix2x4),
        
        GraphicsType.FloatMatrix3X2 => default(FMatrix3x2),
        GraphicsType.FloatMatrix3X3 => FMatrix3x3.Identity,
        GraphicsType.FloatMatrix3X4 => default(FMatrix3x4),
        
        GraphicsType.FloatMatrix4X2 => default(FMatrix4x2),
        GraphicsType.FloatMatrix4X3 => default(FMatrix4x3),
        GraphicsType.FloatMatrix4X4 => FMatrix4x4.Identity,

        _ => default
    };

    /// <summary>
    /// Проверить, существует ли шейдер для материала.
    /// </summary>
    /// <returns>True, если шейдер существует, иначе false</returns>
    public bool IsShaderExists()
    {
        // var buffer = Igdrasil.Context?.GetShaderBuffer();
        // return buffer != null && buffer.Contains(ShaderName);
        return false;
    }

    /// <summary>
    /// Применить материал к шейдеру с валидацией типов.
    /// </summary>
    public bool Apply()
    {
        var shader = GetShader();
        if (shader == null) return false;

        shader.Apply();
        _shaderUniformsCache ??= new Dictionary<string, UniformInfo>(shader.GetUniformsInfo());

        ApplyMaterialBindings(shader);

        return true;
    }

    /// <summary>
    /// Применить одно значение uniform в зависимости от его типа.
    /// </summary>
    private void ApplyUniform(IShader shader, string name, object value, bool? transposeOverride = null)
    {
        var transpose = transposeOverride ?? GetTranspose(name);
        switch (value)
        {
            case uint uval: shader.SetUniform(name, uval); break;
            case int ival: shader.SetUniform(name, ival); break;
            case float fval: shader.SetUniform(name, fval); break;
            case double dval: shader.SetUniform(name, dval); break;
            case string when IsSamplerUniform(name): shader.SetUniform(name, 0); break;

            case FVector2 v2: shader.SetUniform(name, v2); break;
            case IVector2 iv2: shader.SetUniform(name, iv2); break;
            case FVector3 v3: shader.SetUniform(name, v3); break;
            case IVector3 iv3: shader.SetUniform(name, iv3); break;
            case FVector4 v4: shader.SetUniform(name, v4); break;
            case IVector4 iv4: shader.SetUniform(name, iv4); break;

            case FMatrix2x2 m22: shader.SetUniform(name, m22, transpose); break;
            case FMatrix2x3 m23: shader.SetUniform(name, m23, transpose); break;
            case FMatrix2x4 m24: shader.SetUniform(name, m24, transpose); break;
            case FMatrix3x2 m32: shader.SetUniform(name, m32, transpose); break;
            case FMatrix3x3 m33: shader.SetUniform(name, m33, transpose); break;
            case FMatrix3x4 m34: shader.SetUniform(name, m34, transpose); break;
            case FMatrix4x2 m42: shader.SetUniform(name, m42, transpose); break;
            case FMatrix4x3 m43: shader.SetUniform(name, m43, transpose); break;
            case FMatrix4x4 m44: shader.SetUniform(name, m44, transpose); break;
        }
    }

    /// <summary>
    /// Получить флаг транспонирования для матрицы из расширенных свойств.
    /// </summary>
    private bool GetTranspose(string uniformName) 
        => Properties.TryGetValue($"{uniformName}_transpose", out var val) && val is true;

    /// <summary>
    /// Применить базовые свойства материала (матрицы трансформации) к шейдеру.
    /// </summary>
    /// <param name="viewport">Вьюпорт для получения матриц преобразования</param>
    /// <param name="transform">Матрица трансформации объекта</param>
    /// <returns>True, если шейдер существует и свойства применены, иначе false</returns>
    // public bool ApplyBaseProperties(Viewport? viewport, FMatrix4x4 transform)
    // {
    //     var shader = GetShader();
    //     if (shader == null) return false;
    //
    //     var definition = GetShaderDefinition();
    //     var handledTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    //     if (definition != null)
    //     {
    //         foreach (var binding in definition.Bindings.Where(binding => binding.SourceKind == ShaderBindingSourceKind.Engine))
    //         {
    //             if (!TryResolveEngineValue(binding.SourceName, viewport, transform, out var value) || value == null)
    //                 continue;
    //             ApplyUniform(shader, binding.TargetName, value, binding.Transpose);
    //             handledTargets.Add(binding.TargetName);
    //         }
    //     }
    //
    //     ApplyLegacyBaseUniforms(shader, viewport, transform, handledTargets);
    //     return true;
    // }

    private void ApplyMaterialBindings(IShader shader)
    {
        var definition = GetShaderDefinition();
        var boundProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (definition != null)
        {
            foreach (var binding in definition.Bindings.Where(binding => binding.SourceKind == ShaderBindingSourceKind.Property))
            {
                boundProperties.Add(binding.SourceName);
                if (!Properties.TryGetValue(binding.SourceName, out var value) || value == null)
                    continue;

                TryApplyUniform(shader, binding.TargetName, value, binding.Transpose);
            }
        }

        foreach (var (name, value) in Properties)
        {
            if (value == null || boundProperties.Contains(name)) continue;
            TryApplyUniform(shader, name, value);
        }
    }

    // private void ApplyLegacyBaseUniforms(IShader shader, Viewport? viewport, FMatrix4x4 transform, ISet<string> handledTargets)
    // {
    //     if (!handledTargets.Contains("world_to_view"))
    //         shader.SetUniform("world_to_view", viewport?.WorldToViewMatrix ?? FMatrix4x4.Identity, false);
    //     if (!handledTargets.Contains("view_to_world"))
    //         shader.SetUniform("view_to_world", viewport?.WorldToViewMatrix.Inverse ?? FMatrix4x4.Identity, false);
    //     if (!handledTargets.Contains("view_to_screen"))
    //         shader.SetUniform("view_to_screen", viewport?.ViewToScreenMatrix ?? FMatrix3x3.Identity, false);
    //     if (!handledTargets.Contains("screen_to_view"))
    //         shader.SetUniform("screen_to_view", viewport?.ScreenToViewMatrix ?? FMatrix3x3.Identity, false);
    //     if (!handledTargets.Contains("object_to_world"))
    //         shader.SetUniform("object_to_world", transform, false);
    //     if (!handledTargets.Contains("world_to_object"))
    //         shader.SetUniform("world_to_object", transform.Inverse, false);
    //     if (!handledTargets.Contains("screen_size"))
    //         shader.SetUniform("screen_size", viewport?.ViewRect ?? new IVector2(1280, 720));
    // }

    private void TryApplyUniform(IShader shader, string name, object value, bool? transposeOverride = null)
    {
        try
        {
            ApplyUniform(shader, name, value, transposeOverride);
        }
        catch (Exception ex)
        {
            // Igdrasil.Logger?.Warning($"Failed to apply uniform '{name}': {ex.Message}");
        }
    }

    private IShaderDefinitionSource? GetShaderDefinition() =>
        ShaderDefinitionRegistry.TryGet(ShaderName, out var definition) ? definition : null;

    private bool IsSamplerUniform(string name) =>
        _shaderUniformsCache?.TryGetValue(name, out var info) is true && info.IsSampler;

    // private static bool TryResolveEngineValue(string sourceName, Viewport? viewport, FMatrix4x4 transform, out object? value)
    // {
    //     switch (NormalizeSourceName(sourceName))
    //     {
    //         case "worldtoview":
    //             value = viewport?.WorldToViewMatrix ?? FMatrix4x4.Identity;
    //             return true;
    //         case "viewtoworld":
    //             value = viewport?.WorldToViewMatrix.Inverse ?? FMatrix4x4.Identity;
    //             return true;
    //         case "viewtoscreen":
    //             value = viewport?.ViewToScreenMatrix ?? FMatrix3x3.Identity;
    //             return true;
    //         case "screentoview":
    //             value = viewport?.ScreenToViewMatrix ?? FMatrix3x3.Identity;
    //             return true;
    //         case "objecttoworld":
    //             value = transform;
    //             return true;
    //         case "worldtoobject":
    //             value = transform.Inverse;
    //             return true;
    //         case "screensize":
    //             value = viewport?.ViewRect ?? new IVector2(1280, 720);
    //             return true;
    //         default:
    //             value = null;
    //             return false;
    //     }
    // }

    private static string NormalizeSourceName(string name) =>
        new(name.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
    /// <summary>
    /// Получить локацию атрибута в шейдере по имени.
    /// </summary>
    /// <param name="name">Имя атрибута</param>
    /// <returns>Локация атрибута или null, если атрибут не найден</returns>
    public uint? GetAttributeLocation(string name)
    {
        var shader = GetShader();
        return shader?.GetAttributeLocation(name);
    }

    /// <summary>
    /// Установить значение uniform свойства.
    /// Автоматически обновляет Properties без необходимости в типизированных методах.
    /// </summary>
    public void SetValue(string name, object? value)
    {
        Properties[name] = value;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="val">Значение uniform свойства</param>
    public void SetValue(string name, uint val) => Properties[name] = val;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="val">Значение uniform свойства</param>
    public void SetValue(string name, int val) => Properties[name] = val;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="val">Значение uniform свойства</param>
    public void SetValue(string name, float val) => Properties[name] = val;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="val">Значение uniform свойства</param>
    public void SetValue(string name, double val) => Properties[name] = val;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="vec">Значение uniform свойства</param>
    public void SetValue(string name, FVector2 vec) => Properties[name] = vec;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="vec">Значение uniform свойства</param>
    public void SetValue(string name, IVector2 vec) => Properties[name] = vec;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="vec">Значение uniform свойства</param>
    public void SetValue(string name, FVector3 vec) => Properties[name] = vec;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="vec">Значение uniform свойства</param>
    public void SetValue(string name, IVector3 vec) => Properties[name] = vec;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="vec">Значение uniform свойства</param>
    public void SetValue(string name, FVector4 vec) => Properties[name] = vec;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="vec">Значение uniform свойства</param>
    public void SetValue(string name, IVector4 vec) => Properties[name] = vec;

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix2x2 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix2x3 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix2x4 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix3x2 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix3x3 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix3x4 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix4x2 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix4x3 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Установить значение uniform свойства с типизацией.
    /// </summary>
    /// <param name="name">Имя uniform свойства</param>
    /// <param name="mtx">Значение uniform свойства</param>
    /// <param name="transpose">Флаг транспонирования матрицы</param>
    public void SetValue(string name, FMatrix4x4 mtx, bool transpose = false)
    {
        Properties[name] = mtx;
        if (transpose) Properties[$"{name}_transpose"] = true;
    }

    /// <summary>
    /// Получить информацию об uniforms в шейдере (для отладки и редактора).
    /// </summary>
    public IReadOnlyDictionary<string, UniformInfo> GetShaderUniforms() => 
        GetShader()?.GetUniformsInfo() ?? new Dictionary<string, UniformInfo>();

    /// <summary>
    /// Проверить, существует ли uniform с указанным именем в шейдере.
    /// </summary>
    public bool HasUniform(string name) => 
        GetShader()?.GetUniformsInfo().ContainsKey(name) ?? false;

    /// <summary>
    /// Получить значение uniform свойства.
    /// </summary>
    public object? GetValue(string name) => 
        Properties.TryGetValue(name, out var value) ? value : null;
}
