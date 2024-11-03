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
        private ObservableCollection<object> _menuItems = [];

        [ObservableProperty]
        private ObservableCollection<object> _footerMenuItems = [];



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

        private NavigationViewItem _settings = new()
        {
            Content = "Settings",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
            TargetPageType = typeof(Views.Pages.SettingsPage)
        };

        public void ShowHome()
        {
            if (!MenuItems.Contains(_home))
                MenuItems.Add(_home);
            
            if (!FooterMenuItems.Contains(_settings))
                FooterMenuItems.Add(_settings);
        }
        public void HideHome()
        {
            
            if (MenuItems.Contains(_home)) 
                MenuItems.Remove(_home);
            
            if (!FooterMenuItems.Contains(_settings)) 
                FooterMenuItems.Remove(_settings);
        }
        public void UpdateMenu()
        {
            if (ProjectManager.IsProjectLoaded)
            {
                if (!MenuItems.Contains(_editor)) MenuItems.Add(_editor);
                if (!MenuItems.Contains(_build)) MenuItems.Add(_build);
            }
            else
            {
                if (MenuItems.Contains(_editor)) MenuItems.Remove(_editor);
                if (MenuItems.Contains(_editor)) MenuItems.Remove(_build);
            }
        }
    }
}
