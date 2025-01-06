using System.Collections;
using System.Globalization;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Localization;

public class LocalizedAsset<T> : GameObject,
    ILocalizedAsset,
    IEnumerable<KeyValuePair<string, T>>
{
    [SerializableField] private readonly Dictionary<string, T> _localizedAssets = new();

    public LocalizedAsset() { }
    
    public Type Type => typeof(T);
    public T? Value { get; private set; }


    public event Action<T?>? OnChanged;

    public T this[CultureInfo info]
    {
        get => _localizedAssets[info.ThreeLetterISOLanguageName];
        set => _localizedAssets[info.ThreeLetterISOLanguageName] = value;
    }

    object ILocalizedAsset.this[CultureInfo info]
    {
        get => _localizedAssets[info.ThreeLetterISOLanguageName];
        set => _localizedAssets[info.ThreeLetterISOLanguageName] = (T)value;
    }

    public void Remove(CultureInfo info) =>
        _localizedAssets.Remove(info.ThreeLetterISOLanguageName);

    public bool Contains(CultureInfo info) =>
        _localizedAssets.ContainsKey(info.ThreeLetterISOLanguageName);

    public T this[string language]
    {
        get => _localizedAssets[language];
        set => _localizedAssets[language] = value;
    }

    object ILocalizedAsset.this[string language]
    {
        get => _localizedAssets[language];
        set => _localizedAssets[language] = (T)value;
    }

    public void Remove(string language) =>
        _localizedAssets.Remove(language);

    public bool Contains(string language) =>
        _localizedAssets.ContainsKey(language);

    public void ChangeLanguage(string language)
    {
        Value = _localizedAssets.GetValueOrDefault(language);
        OnChanged?.Invoke(Value);
    }

    public IEnumerator<KeyValuePair<string, T>> GetEnumerator() =>
        _localizedAssets.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => Value?.ToString() ?? string.Empty;
}