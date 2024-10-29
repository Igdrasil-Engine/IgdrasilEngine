using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilEditorLite.Helpers.ContextMenus.Variants;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using MenuItem = System.Windows.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilEditorLite.Helpers.ContextMenus;

public static class ContextMenuFactory
{
    private static readonly IContextMenuGenerator[] Variants = {
        // Global
        new DeleteMenuItemGenerator(),
        new RenameMenuItemGenerator("Rename"),
        
        // Local
        new CollectionMenuGenerator(),
        new EntityMenuGenerator(),
        new FileMenuGenerator()
    };

    public static ContextMenu? Create(object root, Action<string, object?> update, Func<string, bool> updateExists)
    {
        var menu = new ContextMenu();
        var exists = false;
        foreach (var variant in Variants)
            if (variant.TryApply(menu, root, update, updateExists))
                exists = true;
        return exists ? menu : null;
    }
}