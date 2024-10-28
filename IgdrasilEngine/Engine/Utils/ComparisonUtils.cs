namespace IgdrasilEngine.Engine.Utils;

public static class ComparisonUtils
{
    public static bool CompareDictionaries<TKey, TValue>(
        Dictionary<TKey, TValue> dict1,
        Dictionary<TKey, TValue> dict2
    ) where TKey : notnull
    {
        if (dict1 == dict2) return true;
        if (dict1 == null || dict2 == null) return false;
        if (dict1.Count != dict2.Count) return false;

        var valueComparer = EqualityComparer<TValue>.Default;

        foreach (var kvp in dict1)
        {
            if (!dict2.TryGetValue(kvp.Key, out var value2)) return false;
            if (!valueComparer.Equals(kvp.Value, value2)) return false;
        }

        return true;
    }
}