namespace SapphireCodegen.Utils;

public static class Merger
{
    public static void MergeDictionary(
        IReadOnlyDictionary<string, object> src, 
        IDictionary<string, object> dst
    )
    {
        foreach (var (key, value) in src)
            if (!dst.TryAdd(key, value))
                switch (value)
                {
                    case IReadOnlyDictionary<string, object> srcDict 
                        when dst[key] is IDictionary<string, object> dstDict:
                        MergeDictionary(srcDict, dstDict);
                        break;
                    case ICollection<object> srcEnum
                        when dst[key] is IEnumerable<object> dstEnum:
                        MergeCollections(srcEnum, dstEnum);
                        break;
                    default:
                        dst[key] = value;
                        break;
                }
    }

    private static void MergeCollections(ICollection<object> srcEnum, IEnumerable<object> dstEnum)
    {
        foreach (var o in dstEnum)
            if (!srcEnum.Contains(o))
                srcEnum.Add(o);
    }
}