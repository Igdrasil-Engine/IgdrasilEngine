namespace IgdrasilEngine.Engine.Utils;

public static class UID
{
    private static readonly Random Random = new(Convert.ToUInt64(DateTime.Now.Ticks));
    
    public static long Generate(IEnumerator<long> exclude)
    {
        var id = Random.NextLong();
        while (exclude.MoveNext())
        {
            if (exclude.Current != id) continue;
            exclude.Reset();
            id = Random.NextLong();
        }
        return id;
    }
    public static int Generate(IEnumerator<int> exclude)
    {
        var id = Random.NextInt();
        while (exclude.MoveNext())
        {
            if (exclude.Current != id) continue;
            exclude.Reset();
            id = Random.NextInt();
        }
        return id;
    }
}