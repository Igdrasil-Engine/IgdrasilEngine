using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilEditorLite.Helpers.ContextMenus.Variants;

public class EntityMenuGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object root, Action<string, object?> reqest,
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
            var types = ProjectManager.Assemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type =>
                    typeof(Component).IsAssignableFrom(type) &&
                    type is { IsAbstract: false, IsInterface: false, IsGenericType: false });

            var template = TemplateGenerator.CreateDataTemplate(() =>
            {
                var block = new TextBlock();
                block.SetBinding(System.Windows.Controls.TextBlock.TextProperty, new Binding("Name"));
                return block;
            });
            var dialog = new ComboDialog("Add component...", types, template);
            if (dialog.ShowDialog() is not true) return;
            entity.AddComponent((Component)((Type)dialog.SelectedValue).CreateInstance(true));
            reqest("update", null);
        };
        menu.Items.Add(addComponent);
        
        return true;
    }
}