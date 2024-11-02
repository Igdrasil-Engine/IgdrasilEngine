using System.Globalization;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Localization;

public class LocalizedString : GameObject
{
    [SerializableField] private readonly Dictionary<string, string> _localizedStrings = new();

    public LocalizedString() {}
    
    
    public string Text { get; private set; }
    
    
    public event Action<string>? OnChanged;
    
    
    public string this[CultureInfo info]
    {
        get => _localizedStrings[info.ThreeLetterISOLanguageName];
        set => _localizedStrings[info.ThreeLetterISOLanguageName] = value;
    } 
    
    public void Remove(CultureInfo info) =>
        _localizedStrings.Remove(info.ThreeLetterISOLanguageName);
    
    public bool Contains(CultureInfo info) =>
        _localizedStrings.ContainsKey(info.ThreeLetterISOLanguageName);
    
    public string this[string language]
    {
        get => this[CultureInfo.GetCultureInfo(language)];
        set => this[CultureInfo.GetCultureInfo(language)] = value;
    }
    public void Remove(string language) =>
        Remove(CultureInfo.GetCultureInfo(language));
    public bool Contains(string language) =>
        Contains(CultureInfo.GetCultureInfo(language));
    
    protected internal void ChangeLanguage(string language)
    {
        Text = _localizedStrings.GetValueOrDefault(language, _localizedStrings.Values.FirstOrDefault(""));
        OnChanged?.Invoke(Text);
    }

    public override string ToString()
    {
        return Text;
    }
}