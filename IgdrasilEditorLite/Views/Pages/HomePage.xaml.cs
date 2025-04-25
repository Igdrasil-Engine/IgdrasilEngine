using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Helpers.Converters;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEditorLite.Views.Windows;
using IgdrasilEngine.Engine;
using IgdrasilEngineEditorUtilities.Tools.Engine;
using ProjectManager = IgdrasilEngineEditorUtilities.Tools.Building.ProjectManager;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace IgdrasilEditorLite.Views.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            ProjectManager.Init();
            InitializeComponent();
        }

        private void DebugMode_Checked(object sender, RoutedEventArgs e)
        {
            if (DebugMode.IsChecked.HasValue)
                IgdrasilStaticLoader.IsDebug = DebugMode.IsChecked.Value;
        }

        private void ThreadCount_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                IgdrasilStaticLoader.ThreadCount = Convert.ToInt32(ThreadCount.Text);
            } catch { }
        }

        private void SceneName_TextChanged(object sender, TextChangedEventArgs e)
        {
            IgdrasilStaticLoader.StartScene = SceneName.Text;
        }

        private void NewProject_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Multiselect = false
            };
            if (dialog.ShowDialog() is not true) return;

            var template = TemplateGenerator.CreateDataTemplate(() =>
            {
                var block = new TextBlock();
                block.SetBinding(System.Windows.Controls.TextBlock.TextProperty, new MultiBinding
                {
                    Bindings =
                    {
                        new Binding("Version"),
                        new Binding("Name"),
                        new Binding("Tag"),
                    },
                    Converter = new FormatConverter(),
                    ConverterParameter = "{0} - {1} ({2})",
                });
                return block;
            });
            var comboDialog = new ComboDialog("Engine version selection...", VersionManager.EngineVersions, template);
            if (comboDialog.ShowDialog() is not true) return;
            try
            {
                ProjectManager.Create(
                    dialog.FolderName,
                    dialog.FolderName[(dialog.FolderName.LastIndexOf('\\') + 1)..],
                    () => comboDialog.SelectedValue as EngineVersionData);
                
                (Window.GetWindow(this) as MainWindow)?.ViewModel.UpdateMenu();
                ReloadPackages();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.TargetSite?.Name + "\n" + ex.Message,
                    "Project creation failed!",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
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

            if (result is not true) return;
            var path = dialog.FileName.Replace(Path.GetFileName(dialog.FileName), "");
                
            try
            {
                ProjectManager.Load(path);
                (Window.GetWindow(this) as MainWindow)?.ViewModel.UpdateMenu();
                ReloadPackages();
            }
            catch (Exception ex)
            {
                ProjectManager.Unload();
                MessageBox.Show(
                    ex.TargetSite?.Name + "\n" + ex.Message, 
                    "Project loading failed!", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error
                );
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

        private void Add_Package_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PackageDialog("Packages");
            dialog.ShowDialog();
            ReloadPackages();
        }

        private void Revert_Click(object sender, RoutedEventArgs e)
        {
            var path = ProjectManager.ProjectPath;
            if (path == null) return;
            ProjectManager.UnloadWithoutSave();
            ProjectManager.Load(path);
            ReloadPackages();
        }


        private void Remove_Package_Click(object sender, RoutedEventArgs e)
        {
            var item = sender as MenuItem;
            ProjectManager.RemovePackage(item?.Tag as ProjectManager.PackageInfo);
            ReloadPackages();
        }

        private void ReloadPackages() => Packages.ItemsSource = ProjectManager.Packages;
    }
}
