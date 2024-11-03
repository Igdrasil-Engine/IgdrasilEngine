using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilAssetBundleEditor.ViewModels.Pages;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilEditorLite.Helpers.ContextMenus;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilAssetBundleEditor.Helpers.ContextMenus.Variants;

public class ReferenceMenuGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        if (root is not IReference) return false;
        if (requestExists("change_type"))
        {
            var changeType = new MenuItem
            {
                Header = "Change Type",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Wrench24 }
            };
            changeType.Click += (_, _) =>
            {
                var dict = new Dictionary<string, Type>
                {
                    { "Array", typeof(ArrayReference) },
                    { "Link", typeof(LinkReference) },
                    { "Null", typeof(NullReference) },
                    { "Real Number", typeof(RealNumberReference) },
                    { "Signed Number", typeof(SignedNumberReference) },
                    { "String", typeof(StringReference) },
                    { "Unsigned Number", typeof(UnsignedNumberReference) }
                };
                var dialog = new ComboDialog("Add Reference", dict.Keys);
                if (dialog.ShowDialog() is not true) return;
                reqest("change_type", dict[(string)dialog.SelectedValue].CreateInstance(true));
            };
            menu.Items.Add(changeType);
        }

        if (root is not ArrayReference array || !requestExists("update")) return true;
        var addReference = new MenuItem
        {
            Header = "Add Reference",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Wrench24 }
        };
        addReference.Click += (_, _) =>
        {
            var dict = new Dictionary<string, Type>
            {
                { "Array", typeof(ArrayReference) },
                { "Link", typeof(LinkReference) },
                { "Null", typeof(NullReference) },
                { "Real Number", typeof(RealNumberReference) },
                { "Signed Number", typeof(SignedNumberReference) },
                { "String", typeof(StringReference) },
                { "Unsigned Number", typeof(UnsignedNumberReference) }
            };
            var dialog = new ComboDialog("Add Reference", dict.Keys);
            if (dialog.ShowDialog() is not true) return;
            array.References.Add((IReference)dict[(string)dialog.SelectedValue]
                .CreateInstance(true));
            reqest("update", null);
        };
        menu.Items.Add(addReference);
        return true;
    }
}