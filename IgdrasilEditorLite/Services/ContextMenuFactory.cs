using System.Reflection;
using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Tools.Building;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using Wpf.Ui.Controls;
using MenuItem = System.Windows.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilEditorLite.Services;

public static class ContextMenuFactory
{
    public static ContextMenu GetSceneEditorContextMenu(GameObject gameObject, Action? remove, Action<string>? rename, Action update)
    {
        var menu = new ContextMenu();
        if (remove != null)
        {
            var delete = new MenuItem
            {
                Header = "Delete",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Delete24 }
            };
            delete.Click += (_, _) =>
            {
                remove(); 
                update();
            };
            menu.Items.Add(delete);
        }

        switch (gameObject)
        {
            case Collection collection:
                if (rename != null)
                {
                    var renameItem = new MenuItem
                    {
                        Header = "Rename",
                        Icon = new SymbolIcon { Symbol = SymbolRegular.Rename24 }
                    };
                    renameItem.Click += (_, _) =>
                    {
                        var dialog = new StringDialog("Collection rename...");
                        if (dialog.ShowDialog() is true)
                            rename(dialog.SelectedValue);
                    };
                    menu.Items.Add(renameItem);
                }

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
                        update();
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
                    update();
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
                        block.SetBinding(TextBlock.TextProperty, new Binding("Name"));
                        return block;
                    });
                    var dialog = new ComboDialog("Add system...", types, template);
                    if (dialog.ShowDialog() is not true) return;
                    collection.Systems.Add(
                        (IgdrasilEngine.Engine.ECS.System)((Type)dialog.SelectedValue).CreateInstance(true));
                    update();
                };
                menu.Items.Add(addSystem);

                break;
            case Entity entity:
                var addComponent = new MenuItem
                {
                    Header = "Add Component",
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Add24 }
                };
                addComponent.Click += (_, _) =>
                {
                    var types = ProjectManager.Assemblies.SelectMany(assembly => assembly.GetTypes())
                        .Where(type =>
                            typeof(Component).IsAssignableFrom(type) &&
                            type is { IsAbstract: false, IsInterface: false, IsGenericType: false });

                    var template = TemplateGenerator.CreateDataTemplate(() =>
                    {
                        var block = new TextBlock();
                        block.SetBinding(TextBlock.TextProperty, new Binding("Name"));
                        return block;
                    });
                    var dialog = new ComboDialog("Add component...", types, template);
                    if (dialog.ShowDialog() is not true) return;
                    entity.AddComponent((Component)((Type)dialog.SelectedValue).CreateInstance(true));
                    update();
                };
                menu.Items.Add(addComponent);
                break;
        }

        return menu;
    }
}