using IgdrasilEngine.Engine.Utils.Trees;
using Microsoft.ClearScript;

namespace IgdrasilEngine.Engine.Scripting.JavaScript;
/// <summary>
/// A tree-based implementation of a property bag for JavaScript scripting.
/// </summary>
/// <param name="pathSplitter">Function to split a path string into its constituent parts.</param>
/// <param name="pathCombiner">Function to combine a collection of keys into a single path string.</param>
/// <param name="parent">Optional parent tree to inherit from.</param>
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