using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilEditorLite.Helpers.ContextMenus.Variants;

public class CollectionMenuGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        if (root is not Collection collection || !requestExists("update")) return false;
        var addCollection = new MenuItem
        {
            Header = "Add Collection",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Add24 }
        };
        addCollection.Click += (_, _) =>
        {
            var dialog = new StringDialog("Collection name...");
            if (dialog.ShowDialog() is not true) return;
            if (collection.Collections.TryAdd(dialog.SelectedValue, new Collection()))
            {
                reqest("update", null);
                return;
            }

            MessageBox.Show(
                "Collection with this name already exists!",
                "Collection adding failed!",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        };
        menu.Items.Add(addCollection);

        var addEntity = new MenuItem
        {
            Header = "Add Entity",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Add24 }
        };
        addEntity.Click += (_, _) =>
        {
            collection.Entities.Add(new Entity { Name = "New Entity" });
            reqest("update", null);
        };
        menu.Items.Add(addEntity);

        var addSystem = new MenuItem
        {
            Header = "Add System",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Add24 }
        };
        addSystem.Click += (_, _) =>
        {
            var types = ProjectManager.Assemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type =>
                    typeof(IgdrasilEngine.Engine.ECS.System).IsAssignableFrom(type) &&
                    type is { IsAbstract: false, IsInterface: false, IsGenericType: false });

            var template = TemplateGenerator.CreateDataTemplate(() =>
            {
                var block = new TextBlock();
                block.SetBinding(System.Windows.Controls.TextBlock.TextProperty, new Binding("Name"));
                return block;
            });
            var dialog = new ComboDialog("Add system...", types, template);
            if (dialog.ShowDialog() is not true) return;
            collection.Systems.Add(
                (IgdrasilEngine.Engine.ECS.System)((Type)dialog.SelectedValue).CreateInstance(true));
            reqest("update", null);
        };
        menu.Items.Add(addSystem);
        
        return true;
    }
}