namespace IgdrasilEngine.Engine.Localization;

public class Localization : GameObject
{
    private readonly Dictionary<string, string> _translations = new();
    

    public void AddTranslation(string tag, string translation)
    {
        _translations.Add(tag, translation);
    }

    public bool HasTranslation(string tag)
    {
        return _translations.ContainsKey(tag);
    }
    
    public string Translate(string tag)
    {
        return _translations[tag];
    }

    public Dictionary<string, string>.KeyCollection TranslationTags()
    {
        return _translations.Keys;
    }
}