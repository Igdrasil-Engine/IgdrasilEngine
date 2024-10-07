using System.Collections.Generic;

namespace IgdrasilEngineEditor.Tools.Packing;

public interface IPackingRule
{
    public int Priority { get; }
    public string PackTo(object obj, string prevRuleVariant, IReadOnlyCollection<string> pickedNames);
}