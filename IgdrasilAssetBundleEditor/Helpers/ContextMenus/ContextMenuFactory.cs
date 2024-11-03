using System.Windows.Controls;
using IgdrasilAssetBundleEditor.Helpers.ContextMenus.Variants;
using IgdrasilEditorLite.Helpers.ContextMenus;
using IgdrasilEditorLite.Helpers.ContextMenus.Variants;

namespace IgdrasilAssetBundleEditor.Helpers.ContextMenus;

public static class ContextMenuFactory
{
    private static readonly IContextMenuGenerator[] Variants = {
        // Global
        new DeleteMenuItemGenerator(),
        new RenameMenuItemGenerator("Rename"),
        new FileMenuGenerator(),
        
        // Local
        new CollectionMenuGenerator(),
        new EntityMenuGenerator(),
        new DataBlockMenuGenerator(),
        new ReferenceMenuGenerator()
    };

    public static ContextMenu? Create(object? root, Action<string, object?> update, Func<string, bool> updateExists)
    {
        var menu = new ContextMenu();
        var exists = false;
        foreach (var variant in Variants)
            if (variant.TryApply(menu, root, update, updateExists))
                exists = true;
        return exists ? menu : null;
    }
}