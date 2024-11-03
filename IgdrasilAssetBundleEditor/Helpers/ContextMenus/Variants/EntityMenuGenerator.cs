using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilAssetBundleEditor.ViewModels.Pages;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilEditorLite.Helpers.ContextMenus;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilAssetBundleEditor.Helpers.ContextMenus.Variants;

public class EntityMenuGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        if (root is not Entity entity || !requestExists("update")) return false;
        var addComponent = new MenuItem
        {
            Header = "Add Component",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Add24 }
        };
        addComponent.Click += (_, _) =>
        {
            var types = EditorViewModel.Assemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type =>
                    typeof(Component).IsAssignableFrom(type) &&
                    type is { IsAbstract: false, IsInterface: false, IsGenericType: false })
                .ToDictionary(type => {
                    var displayName = type.Name;
                    // if (type.Namespace != null)
                    //     displayName = $"{type.Namespace[(type.Namespace.LastIndexOf('.') + 1)..]}.{displayName}";
                    return $"{type.Assembly.GetName().Name} - {displayName}";
                }, type => type);

            var dialog = new ComboDialog("Add component...", types.Keys);
            if (dialog.ShowDialog() is not true) return;
            entity.AddComponent((Component)types[(string)dialog.SelectedValue].CreateInstance(true));
            reqest("update", null);
        };
        menu.Items.Add(addComponent);
        
        return true;
    }
}