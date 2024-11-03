using System.Collections.ObjectModel;
using Wpf.Ui.Controls;

namespace IgdrasilAssetBundleEditor.ViewModels.Windows
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _applicationTitle = "Igdrasil Asset Bundle Editor";

        [ObservableProperty]
        private ObservableCollection<object> _menuItems =
        [
            new NavigationViewItem
            {
                Content = "Editor",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Edit24 },
                TargetPageType = typeof(Views.Pages.EditorPage)
            },

            new NavigationViewItem
            {
                Content = "DLLs",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Wrench24 },
                TargetPageType = typeof(Views.Pages.AssembliesPage)
            }
        ];

        [ObservableProperty]
        private ObservableCollection<object> _footerMenuItems =
        [
            new NavigationViewItem
            {
                Content = "Settings",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
                TargetPageType = typeof(Views.Pages.SettingsPage)
            }
        ];
    }
}
