using System.Globalization;
using IgdrasilEngine.Editor.Attributes;
using Silk.NET.SDL;

namespace IgdrasilEngine.Engine.Localization;

public class LocalizationTable : GameObject
{
    [SerializableField] private readonly Dictionary<string, LocalizedString> _localizationTable = new();
    public LocalizationTable() { }

    public LocalizedString this[string key]
    {
        get => _localizationTable[key];
        set => _localizationTable[key] = value;
    }
    public void Remove(string key) => _localizationTable.Remove(key);
    public void AutoChangeLanguage() => ChangeLanguage(CultureInfo.CurrentCulture);
    public void ChangeLanguage(CultureInfo info)
    {
        var name = info.ThreeLetterISOLanguageName;
        foreach (var value in _localizationTable.Values)
            value.ChangeLanguage(name);
    }
}