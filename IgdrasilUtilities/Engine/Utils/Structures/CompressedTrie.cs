using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Utils.Structures;

public class CompressedTrie<T> where T : notnull
{
    private readonly Dictionary<string, object> _children = [];

    public bool Add(string key, T value)
    {
        foreach (var pair in _children)
        {
            var index = key.ComputeFirstDifferenceIndex(pair.Key);
            if (index <= 0) continue;
            _children.Remove(pair.Key);
            if (key.Length == index) return false; // Key and value have the same root
            var remainder = key[index..];
            // Key is a suffix of an existing pair, add in trie of the existing pair
            CompressedTrie<T> compressedTrie;
            switch (pair.Value)
            {
                case CompressedTrie<T> existingTrie:
                    compressedTrie = existingTrie;
                    break;
                case CompressedTrieLeaf<T> when index == pair.Key.Length: // Key and value have the same root
                    return false;
                case CompressedTrieLeaf<T> leaf:
                    compressedTrie = new CompressedTrie<T>
                    {
                        _children =
                        {
                            [pair.Key[index..]] = leaf
                        }
                    };
                    break;
                default: // Cannot process non-trie node
                    throw new ArgumentOutOfRangeException(nameof(pair.Value));

            }

            compressedTrie.Add(remainder, value);
            _children[key[..index]] = compressedTrie;
            return true;
        }

        return _children.TryAdd(key, new CompressedTrieLeaf<T>(value));
    }

    public bool Remove(string key)
    {
        foreach (var pair in _children)
        {
            switch (pair.Value)
            {
                case CompressedTrie<T> trie when key.StartsWith(pair.Key):
                    return trie.Remove(key[pair.Key.Length..]);
                case CompressedTrieLeaf<T> leaf when key == pair.Key:
                    _children.Remove(pair.Key);
                    return true;
                default: // Cannot process non-trie node
                    throw new ArgumentOutOfRangeException(nameof(pair.Value));
            }
        }

        return false;
    }

    public bool Contains(string key)
    {
        return _children.Any(pair => pair.Value switch
            {
                CompressedTrie<T> trie => key.StartsWith(pair.Key) && trie.Contains(key[pair.Key.Length..]),
                CompressedTrieLeaf<T> => key == pair.Key,
                _ => throw new ArgumentOutOfRangeException(nameof(pair.Value))
            });
    }

    public bool TryGetValue(string key, [NotNullWhen(true)] out T? value)
    {
        foreach (var pair in _children)
            switch (pair.Value)
            {
                case CompressedTrie<T> trie when key.StartsWith(pair.Key):
                    return trie.TryGetValue(key[pair.Key.Length..], out value);
                case CompressedTrieLeaf<T> leaf when key == pair.Key:
                    value = leaf.Value;
                    return true;
                case CompressedTrie<T>:
                case CompressedTrieLeaf<T>:
                    break;
                default: // Cannot process non-trie node
                    throw new ArgumentOutOfRangeException(nameof(pair.Value));
            }
        value = default;
        return false;
    }

    public bool Search(
        ref string text,
        [NotNullWhen(true)] out string? key,
        [NotNullWhen(true)] out T? value
    )
    {
        foreach (var pair in _children)
            if (text.StartsWith(pair.Key))
            {
                text = text[pair.Key.Length..];
                switch (pair.Value)
                {
                    case CompressedTrie<T> trie:
                        var result = trie.Search(ref text, out key, out value);
                        key = pair.Key + key;
                        return result;
                    case CompressedTrieLeaf<T> leaf:
                        key = pair.Key;
                        value = leaf.Value;
                        return true;
                    default: // Cannot process non-trie node
                        throw new ArgumentOutOfRangeException(nameof(pair.Value));
                }
            }
        key = null;
        value = default;
        return false;
    }
}