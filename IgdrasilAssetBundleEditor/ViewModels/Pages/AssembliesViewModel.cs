using System.Reflection;
using System.Windows.Controls;
using Wpf.Ui.Controls;
using ListViewItem = Wpf.Ui.Controls.ListViewItem;
using MenuItem = Wpf.Ui.Controls.MenuItem;

namespace IgdrasilAssetBundleEditor.ViewModels.Pages
{
    public partial class AssembliesViewModel : ObservableObject
    {
        [ObservableProperty] 
        private List<ListViewItem> _items;

        public void Update()
        {
            List<ListViewItem> items = [];
            foreach (var assembly in EditorViewModel.Assemblies)
            {
                var remove = new MenuItem
                {
                    Header = "Remove",
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Delete24 }
                };
                remove.Click += (_, _) =>
                {
                    EditorViewModel.Assemblies.Remove(assembly);
                    Update();
                };
                items.Add(new ListViewItem {
                    Content = assembly.GetName().FullName,
                    ContextMenu = new ContextMenu
                    {
                        Items =
                        {
                            new MenuItem
                            {
                                Header = "Add",
                                Icon = new SymbolIcon { Symbol = SymbolRegular.Add24 },
                                Command = AddCommand
                            },
                            remove
                        }
                    }
                });
            }
            Items = items;
        }

        [RelayCommand]
        private void Add()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Multiselect = true,
                Filter = "Dynamic Library (*.dll)|*.dll"
            };
            if (dialog.ShowDialog() is not true) return;
            foreach (var fileName in dialog.FileNames)
                EditorViewModel.Assemblies.Add(Assembly.LoadFile(fileName));
            Update();
        }
    }
}
