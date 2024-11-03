using System.Collections;
using System.Globalization;
using IgdrasilEngine.Editor.Attributes;
using Silk.NET.SDL;

namespace IgdrasilEngine.Engine.Localization;

public interface ILocalizationTable : IEnumerable<KeyValuePair<string, ILocalizedAsset>>
{
    ILocalizedAsset this[string key] { get; set; }
    void Remove(string key);
    void AutoChangeLanguage();
    void ChangeLanguage(CultureInfo info);
}