using IgdrasilEngine.Engine.Utils.Trees;
using Microsoft.ClearScript;

namespace IgdrasilEngine.Engine.Scripting.JS;

public class PropertyBagTree(
    Func<string, IEnumerable<string>> pathSplitter,
    Func<IEnumerable<string>, string> pathCombiner,
    IReadOnlyTree<string, object?>? parent = null
) : Tree<string, object?>(
    pathSplitter, 
    pathCombiner,
    parent,
    tree => tree.Value == null,
    tree => tree.NodeType == TreeNodeType.Leaf
), IPropertyBag;