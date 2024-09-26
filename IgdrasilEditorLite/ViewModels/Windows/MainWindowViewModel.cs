using System.Collections.ObjectModel;
using Wpf.Ui.Controls;

namespace IgdrasilEditorLite.ViewModels.Windows
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _applicationTitle = "IgdrasilEditorLite";

        [ObservableProperty]
        private ObservableCollection<object> _menuItems = new()
        {
            new NavigationViewItem
            {
                Content = "Home",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
                TargetPageType = typeof(Views.Pages.HomePage)
            },
            new NavigationViewItem
            {
                Content = "Editor",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Edit24 },
                TargetPageType = typeof(Views.Pages.SceneEditorPage),
            },
            new NavigationViewItem
            {
                Content = "Assets",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Folder24 },
                TargetPageType = typeof(Views.Pages.AssetExplorerPage)
            }
        };

        [ObservableProperty]
        private ObservableCollection<object> _footerMenuItems = new()
        {
            // new NavigationViewItem()
            // {
            //     Content = "Settings",
            //     Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
            //     TargetPageType = typeof(Views.Pages.SettingsPage)
            // }
        };

        [ObservableProperty]
        private ObservableCollection<MenuItem> _trayMenuItems = new()
        {
            new MenuItem { Header = "HomePage", Tag = "tray_home" }
        };
    }
}
