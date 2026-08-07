namespace IgdrasilEngine.Editor.Tools;

public interface IPackingRule
{
    public int Priority { get; }
    public string PackTo(AssetPackingContext context, string prevRuleVariant, IReadOnlyCollection<string> pickedNames);
}
