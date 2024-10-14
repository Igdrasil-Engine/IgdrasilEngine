using System.Windows.Controls;
using IgdrasilEditorLite.Tools.Building;
using IgdrasilEditorLite.ViewModels.Pages;

namespace IgdrasilEditorLite.Views.Pages
{
    public partial class BuildGraphPage : Page
    {
        public BuildGraphPage()
        {
            InitializeComponent();
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            ProjectManager.Save();
            (DataContext as BuildGraphViewModel)?.Save();
        }

        private void OnBuild(object sender, RoutedEventArgs e)
        {
            ProjectManager.Build();
        }

        private void OnReload(object sender, RoutedEventArgs e)
        {
            (DataContext as BuildGraphViewModel)?.Reload();
        }
    }
}
