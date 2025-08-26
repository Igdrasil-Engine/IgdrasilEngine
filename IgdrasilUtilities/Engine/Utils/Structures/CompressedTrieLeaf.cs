namespace IgdrasilEngine.Engine.Utils.Structures;

internal class CompressedTrieLeaf<T> where T : notnull
{
    public T Value { get; }

    public CompressedTrieLeaf(T value)
    {
        Value = value;
    }
}