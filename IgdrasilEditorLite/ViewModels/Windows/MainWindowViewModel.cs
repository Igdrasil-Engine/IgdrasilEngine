using System.Collections.ObjectModel;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;

namespace IgdrasilEditorLite.ViewModels.Windows
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _applicationTitle = "IgdrasilEditorLite";

        [ObservableProperty]
        private ObservableCollection<object> _menuItems = new();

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



        private NavigationViewItem _editor = new()
        {
            Content = "Editor",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Edit24 },
            TargetPageType = typeof(Views.Pages.EditorPage),
        };

        private NavigationViewItem _build = new()
        {
            Content = "Build",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Wrench24 },
            TargetPageType = typeof(Views.Pages.BuildGraphPage),
        };

        private NavigationViewItem _home = new()
        {
            Content = "Home",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
            TargetPageType = typeof(Views.Pages.HomePage)
        };

        public void ShowHome()
        {
            if (!_menuItems.Contains(_home)) 
                _menuItems.Add(_home);
        }
        public void HideHome()
        {
            
            if (_menuItems.Contains(_home)) 
                _menuItems.Remove(_home);
        }
        public void UpdateMenu()
        {
            if (ProjectManager.IsProjectLoaded)
            {
                if (!_menuItems.Contains(_editor)) _menuItems.Add(_editor);
                if (!_menuItems.Contains(_build)) _menuItems.Add(_build);
            }
            else
            {
                if (_menuItems.Contains(_editor)) _menuItems.Remove(_editor);
                if (_menuItems.Contains(_editor)) _menuItems.Remove(_build);
            }
        }
    }
}
