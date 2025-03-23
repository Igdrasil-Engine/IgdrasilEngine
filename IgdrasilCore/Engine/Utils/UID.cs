namespace IgdrasilEngine.Engine.Utils;

public static class UID
{
    private static readonly Random Random = new(Convert.ToUInt64(DateTime.Now.Ticks));
    private static readonly HashSet<long> LongExclude = new();
    private static readonly HashSet<int> IntExclude = new();

    public static long GenerateLong(ICollection<long> exclude)
    {
        var id = Random.NextLong();
        while (exclude.Contains(id)) 
            id = Random.NextLong();
        try { exclude.Add(id); } catch { /*ignored*/ }
        return id;
    }
    public static long GenerateLong(IEnumerable<long> exclude)
    {
        var id = Random.NextLong();
        while (exclude.Contains(id)) 
            id = Random.NextLong();
        return id;
    }
    public static long GenerateLong() => GenerateLong(LongExclude);
    public static void ResetLong() => LongExclude.Clear();
    
    
    public static int GenerateInt(ICollection<int> exclude)
    {
        var id = Random.NextInt();
        while (exclude.Contains(id)) 
            id = Random.NextInt();
        try { exclude.Add(id); } catch { /*ignored*/ }
        return id;
    }
    public static int GenerateInt(IEnumerable<int> exclude)
    {
        var id = Random.NextInt();
        while (exclude.Contains(id)) 
            id = Random.NextInt();
        return id;
    }
    public static int GenerateInt() => GenerateInt(IntExclude);
    public static void ResetInt() => IntExclude.Clear();
}