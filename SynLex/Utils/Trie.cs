namespace SynLex.Utils;

/// <summary>
/// Префиксное дерево для эффективного поиска строк.
/// Используется для распознавания ключевых слов и операторов в лексере.
/// </summary>
public class Trie
{
    /// <summary>
    /// Флаг конца слова в данном узле
    /// </summary>
    private bool _endOfWord;
    
    /// <summary>
    /// Дочерние узлы дерева по символам
    /// </summary>
    private readonly Dictionary<char, Trie> _children = new();
    
    /// <summary>
    /// Добавляет строку в префиксное дерево
    /// </summary>
    /// <param name="text">Строка для добавления</param>
    /// <returns>Текущий узел Trie для цепочки вызовов</returns>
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
    
    /// <summary>
    /// Добавляет несколько строк в префиксное дерево
    /// </summary>
    /// <param name="texts">Коллекция строк для добавления</param>
    /// <returns>Текущий узел Trie для цепочки вызовов</returns>
    public Trie AddAll(IEnumerable<string> texts)
    {
        foreach (var text in texts) Add(text);
        return this;
    }
    
    /// <summary>
    /// Проверяет, содержится ли начало строки в дереве
    /// </summary>
    /// <param name="text">Строка для проверки</param>
    /// <returns>true, если начало строки найдено</returns>
    public bool ContainStartOf(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        if (_endOfWord) return true;
        return _children.TryGetValue(text[0], out var trie) && 
               trie.ContainStartOf(text[1..]);
    }
    
    /// <summary>
    /// Возвращает минимальную глубину совпадения начала строки
    /// </summary>
    /// <param name="text">Строка для проверки</param>
    /// <returns>Минимальная глубина или -1, если не найдено</returns>
    public int ContainStartMinDepth(string text)
    {
        if (string.IsNullOrEmpty(text)) return -1;
        if (_endOfWord) return 0;
        if (!_children.TryGetValue(text[0], out var trie)) return -1;
        var result = trie.ContainStartMinDepth(text[1..]);
        if (result < 0) return -1;
        return result + 1;
    }
    
    /// <summary>
    /// Возвращает максимальную глубину совпадения начала строки.
    /// Используется для нахождения самого длинного совпадения в лексере.
    /// </summary>
    /// <param name="text">Строка для проверки</param>
    /// <returns>Максимальная глубина или -1, если не найдено</returns>
    public int ContainStartMaxDepth(string text)
    {
        if (string.IsNullOrEmpty(text)) return -1;
        if (!_children.TryGetValue(text[0], out var trie)) return _endOfWord ? 0 : -1;
        var result = trie.ContainStartMinDepth(text[1..]);
        if (result < 0 && !_endOfWord) return -1;
        return result + 1;
    }
}