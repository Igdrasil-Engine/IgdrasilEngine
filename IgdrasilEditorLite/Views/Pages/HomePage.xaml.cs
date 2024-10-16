using System.Diagnostics;
using System.IO;
using System.Windows.Controls;
using IgdrasilAuto.Engine;
using IgdrasilEditorLite.Tools.Building;
using IgdrasilEditorLite.Views.Windows;

namespace IgdrasilEditorLite.Views.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            ProjectManager.Init();
            ThreadCount.Text = "8";
        }

        private void DebugMode_Checked(object sender, RoutedEventArgs e)
        {
            if (DebugMode.IsChecked.HasValue)
                IgdrasilLoader.IsDebug = DebugMode.IsChecked.Value;
        }

        private void ThreadCount_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                IgdrasilLoader.ThreadCount = Convert.ToInt32(ThreadCount.Text);
            } catch { }
        }

        private void SceneName_TextChanged(object sender, TextChangedEventArgs e)
        {
            IgdrasilLoader.StartScene = SceneName.Text;
        }

        private void NewProject_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Multiselect = false
            };
            var result = dialog.ShowDialog();

            if (result == true)
            {
                ProjectManager.Create(dialog.FolderName, dialog.FolderName[(dialog.FolderName.LastIndexOf('\\') + 1)..], "0.5.0");
                (Window.GetWindow(this) as MainWindow)?.ViewModel.UpdateMenu();
            }
        }

        private void OpenProject_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "Game",
                DefaultExt = ".csproj", // Default file extension
                Filter = "C# Project (.csproj)|*.csproj" // Filter files by extension
            };

            var result = dialog.ShowDialog();

            if (result == true)
            {
                var path = dialog.FileName.Replace(Path.GetFileName(dialog.FileName), "");
                ProjectManager.Load(path);
                (Window.GetWindow(this) as MainWindow)?.ViewModel.UpdateMenu();
            }
        }

        private void Compile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ProjectManager.Build();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.TargetSite?.Name + "\n" + ex.Message, 
                    "Project building failed!", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error
                );
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            ProjectManager.Save();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {

            ProjectManager.Update(files =>
            {
                // TODO: Conflict reslover
                return 0;
            });
        }
    }
}
