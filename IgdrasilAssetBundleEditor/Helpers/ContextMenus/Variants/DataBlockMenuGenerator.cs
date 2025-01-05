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

public class DataBlockMenuGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        if (root is not BundleDataBlock block || !requestExists("update")) return false;
        
        var changeType = new MenuItem {
            Header = "Change Type",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Wrench24 }
        };
        changeType.Click += (_, _) => {
            var types = EditorViewModel.Assemblies
                .SelectMany(assembly => assembly.GetTypes())
                .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericType: false})
                .ToDictionary(type => type.FullName ?? type.Name, type => type);
                        
            var dialog = new ComboDialog("Block Type", types.Keys);
            if (dialog.ShowDialog() is not true) return;
            var type = types[(string)dialog.SelectedValue];
            string key;
            // TODO: Not working without refactoring
            // if (bundle.Types.ContainsValue(type)) key = bundle.Types.First(pair => pair.Value == type).Key;
            // else
            // {
            //     key = type.Name;
            //     var count = 0;
            //     while (bundle.Types.ContainsKey(key)) key = $"{type.Name}_{++count}";
            //     bundle.Types.Add(key, type);
            // }
            // block.Type = key;
            reqest("update", null);
        };
        menu.Items.Add(changeType);
        
        var addReference = new MenuItem {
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
            var dialog = new AddReferenceDialog(dict.Keys);
            if (dialog.ShowDialog() is not true) return;
            block.References[dialog.SelectedName] = (IReference)dict[dialog.SelectedType].CreateInstance(true);
            reqest("update", null);
        };
        menu.Items.Add(addReference);
        return true;
    }
}