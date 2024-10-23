using System.Windows.Controls;
using IgdrasilEditorLite.ViewModels.Pages;
using IgdrasilEngineEditorUtilities.Tools.Building;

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
            try
            {
                ProjectManager.Build();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.TargetSite?.DeclaringType?.Name + "\n" + ex.Message, 
                    "Project building failed!", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error
                );
            }
        }

        private void OnReload(object sender, RoutedEventArgs e)
        {
            (DataContext as BuildGraphViewModel)?.Reload();
        }

        private void OnMenuOpen(object sender, ContextMenuEventArgs e)
        {
            
        }
    }
}
