using System.Windows.Controls;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilEditorLite.Helpers.ContextMenus;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;

namespace IgdrasilAssetBundleEditor.Helpers.ContextMenus.Variants;

public class RenameMenuItemGenerator(string title) : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        if (!requestExists("rename")) return false;
        
        var renameItem = new MenuItem
        {
            Header = "Rename",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Rename24 }
        };
        renameItem.Click += (_, _) =>
        {
            var dialog = new StringDialog(title);
            if (dialog.ShowDialog() is true)
                reqest("rename", dialog.SelectedValue);
        };
        menu.Items.Add(renameItem);
        return true;
    }
}