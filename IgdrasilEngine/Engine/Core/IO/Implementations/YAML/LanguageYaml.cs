using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.Core.IO.Implementations.YAML;

public class LanguageYaml : IFileFormat<Dictionary<string, Localization.Localization>>
{
    public void Save(string file, Dictionary<string, Localization.Localization> data)
    {
        var localizations = new Dictionary<YamlNode, YamlNode>();
        foreach (var pair in data)
        {
            var language = new YamlScalarNode(pair.Key);
            var translations = new Dictionary<YamlNode, YamlNode>();
            foreach (var tag in pair.Value.TranslationTags())
            {
                var tagNode = new YamlScalarNode(tag);
                var translationNode = new YamlScalarNode(pair.Value.Translate(tag));
                translations.Add(tagNode, translationNode);
            }
            localizations.Add(language, new YamlMappingNode(translations));
        }
        var yaml = new YamlStream(new YamlDocument(new YamlMappingNode(localizations)));
        yaml.Save(File.CreateText(file));
    }

    public Dictionary<string, Localization.Localization> Load(string file)
    {
        var yaml = new YamlStream();
        yaml.Load(File.OpenText(file));
        if (yaml.Documents[0].RootNode is not YamlMappingNode root)
            throw new IOException("Language YAML parsing error! Languages is not key-value pairs!");
        var data = new Dictionary<string, Localization.Localization>();
        foreach (var (languageNode, translationsNode) in root.Children)
        {
            if (languageNode is not YamlScalarNode language) 
                throw new IOException($"Language YAML parsing error! Wrong language node {languageNode}!");
            if (language.Value == null)  
                throw new IOException("Language YAML parsing error! Language value is null!");
            
            if (translationsNode is not YamlMappingNode translations) 
                throw new IOException($"Language YAML parsing error! Translations of language {language.Value} is not key-value pairs!");
            var localization = new Localization.Localization();
            foreach (var (tagNode, translationNode) in translations.Children)
            {
                if (tagNode is not YamlScalarNode tag) 
                    throw new IOException($"Language YAML parsing error! Wrong tag node {tagNode} in language {language.Value}!");
                if (tag.Value == null) throw new IOException($"Language YAML parsing error! Tag value in language {language.Value} is null!");
                
                if (translationNode is not YamlScalarNode translation)
                    throw new IOException($"Language YAML parsing error! Wrong translation node {translationNode} of tag {tag.Value} in  in language {language.Value}!");
                if (translation.Value == null) 
                    throw new IOException($"Language YAML parsing error! Translation value of tag {tag.Value} in language {language.Value} is null!");
                
                localization.AddTranslation(tag.Value, translation.Value);
            }
            data.Add(language.Value, localization);
        }
        return data;
    }
}