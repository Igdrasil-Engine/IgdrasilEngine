using System.Collections;
using System.Globalization;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.SDL;

namespace IgdrasilEngine.Engine.Localization;

public class LocalizationTable<T> : GameObject, 
    ILocalizationTable,
    IEnumerable<KeyValuePair<string, LocalizedAsset<T>>>
{
    [SerializableField] private readonly Dictionary<string, LocalizedAsset<T>> _localizationTable = new();
    public LocalizationTable() { }

    public LocalizedAsset<T> this[string key]
    {
        get => _localizationTable[key];
        set => _localizationTable[key] = value;
    }
    ILocalizedAsset ILocalizationTable.this[string key]
    {
        get => _localizationTable[key];
        set => _localizationTable[key] = (LocalizedAsset<T>)value;
    }
    public void Remove(string key) => _localizationTable.Remove(key);
    public void AutoChangeLanguage() => ChangeLanguage(CultureInfo.CurrentCulture);
    public void ChangeLanguage(CultureInfo info)
    {
        var name = info.ThreeLetterISOLanguageName;
        foreach (var value in _localizationTable.Values)
            value.ChangeLanguage(name);
    }

    IEnumerator<KeyValuePair<string, ILocalizedAsset>> IEnumerable<KeyValuePair<string, ILocalizedAsset>>.GetEnumerator() =>
        _localizationTable
            .Select(pair => new KeyValuePair<string, ILocalizedAsset>(
                pair.Key,
                pair.Value
            ))
            .GetEnumerator();

    public IEnumerator<KeyValuePair<string, LocalizedAsset<T>>> GetEnumerator() => 
        _localizationTable.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    private void UnsafeSet(string key, object value) => 
        _localizationTable[key] = (LocalizedAsset<T>)value;
}