namespace IgdrasilEngine.Engine.Utils;

public static class UID
{
    private static readonly Random Random = new();
    
    public static long Generate(IEnumerator<long> exclude)
    {
        var id = Random.NextInt64();
        while (exclude.MoveNext())
        {
            if (exclude.Current != id) continue;
            exclude.Reset();
            id = Random.Next();
        }
        return id;
    }
    public static int Generate(IEnumerator<int> exclude)
    {
        var id = Random.Next();
        while (exclude.MoveNext())
        {
            if (exclude.Current != id) continue;
            exclude.Reset();
            id = Random.Next();
        }
        return id;
    }
}