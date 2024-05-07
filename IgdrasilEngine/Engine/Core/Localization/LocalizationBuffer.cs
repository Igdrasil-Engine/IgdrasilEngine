using IgdrasilEngine.Engine.Core.IO;

namespace IgdrasilEngine.Engine.Core.Localization;

public static class LocalizationBuffer
{
    private static Core.Localization.Localization? _localization;
    private static Dictionary<string, Core.Localization.Localization> _localizations = new();

    public static void Load(string file, IFileFormat<Dictionary<string, Core.Localization.Localization>> format, string defaultLocale = "en") 
    {
        _localizations = format.Load(file);

        if (_localizations.TryGetValue(defaultLocale, out var localization))
        {
            _localization = localization;
            return;
        }
        
        var values = _localizations.Values;
        if (values.Count == 0) return;
        
        using var enumerator = values.GetEnumerator();
        enumerator.MoveNext();
        _localization = enumerator.Current;
    }
    public static void Save(string file, IFileFormat<Dictionary<string, Core.Localization.Localization>> format) 
    {
        format.Save(file, _localizations);
    }

    public static void Add(string language, Core.Localization.Localization localization)
    {
        _localizations.Add(language, localization);
    }

    public static void Set(string language)
    {
        if (_localizations.TryGetValue(language, out var localization))
            _localization =  localization;
    }
    public static Core.Localization.Localization? Get()
    {
        return _localization;
    }
}