namespace SynLex.Utils;

public class Trie
{
    private bool _endOfWord;
    private readonly Dictionary<char, Trie> _children = new();
    
    public Trie Add(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            _endOfWord = true;
            return this;
        }
        if (!_children.ContainsKey(text[0]))
            _children[text[0]] = new Trie();
        _children[text[0]].Add(text[1..]);
        return this;
    }
    public Trie AddAll(IEnumerable<string> texts)
    {
        foreach (var text in texts) Add(text);
        return this;
    }
    
    public bool ContainStartOf(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        if (_endOfWord) return true;
        return _children.TryGetValue(text[0], out var trie) && 
               trie.ContainStartOf(text[1..]);
    }
    public int ContainStartMinDepth(string text)
    {
        if (string.IsNullOrEmpty(text)) return -1;
        if (_endOfWord) return 0;
        if (!_children.TryGetValue(text[0], out var trie)) return -1;
        var result = trie.ContainStartMinDepth(text[1..]);
        if (result < 0) return -1;
        return result + 1;
    }
    public int ContainStartMaxDepth(string text)
    {
        if (string.IsNullOrEmpty(text)) return -1;
        if (!_children.TryGetValue(text[0], out var trie)) return _endOfWord ? 0 : -1;
        var result = trie.ContainStartMinDepth(text[1..]);
        if (result < 0 && !_endOfWord) return -1;
        return result + 1;
    }
}