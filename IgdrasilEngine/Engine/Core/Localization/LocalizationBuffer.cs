using IgdrasilEngine.Engine.IO;

namespace IgdrasilEngine.Engine.Localization;

public static class LocalizationBuffer
{
    private static Localization? _localization;
    private static Dictionary<string, Localization> _localizations = new();

    public static void Load(string file, IFileFormat<Dictionary<string, Localization>> format, string defaultLocale = "en") 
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
    public static void Save(string file, IFileFormat<Dictionary<string, Localization>> format) 
    {
        format.Save(file, _localizations);
    }

    public static void Add(string language, Localization localization)
    {
        _localizations.Add(language, localization);
    }

    public static void Set(string language)
    {
        if (_localizations.TryGetValue(language, out var localization))
            _localization =  localization;
    }
    public static Localization? Get()
    {
        return _localization;
    }
}