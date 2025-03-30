using System.Windows.Controls;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;

namespace IgdrasilAssetBundleEditor.Helpers.ContextMenus.Variants;

public class DeleteMenuItemGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        if (!requestExists("remove")) return false;
        var delete = new MenuItem
        {
            Header = "Delete",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Delete24 }
        };
        delete.Click += (_, _) => reqest("remove", null);
        menu.Items.Add(delete);
        return true;
    }
}