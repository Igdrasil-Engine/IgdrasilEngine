using System.Collections;
using System.Globalization;

namespace IgdrasilEngine.Engine.Localization;

public interface ILocalizedAsset : IEnumerable
{
    Type Type { get; }
    object this[CultureInfo info] { get; set; }
    void Remove(CultureInfo info);
    bool Contains(CultureInfo info);
    
    object this[string language] { get; set; }
    void Remove(string language);
    bool Contains(string language);
    void ChangeLanguage(string language);
}