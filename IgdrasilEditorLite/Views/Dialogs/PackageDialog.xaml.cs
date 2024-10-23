using System.Windows.Controls;
using System.Windows.Markup;
using IgdrasilEditorLite.Views.Elements;
using IgdrasilEditorLite.Views.Elements.Packages;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Silk.NET.Vulkan;
using Wpf.Ui.Controls;

namespace IgdrasilEditorLite.Views.Dialogs
{
    public partial class PackageDialog
    {
        public PackageDialog(string title)
        {
            InitializeComponent();
            Title = title;
            TitleBar.Title = title;
        }

        private void ChangeMode(object sender, SelectionChangedEventArgs e)
        {
            View.Content = ModeSelector.SelectedIndex switch
            {
                0 => new FilePackages(this, ".dll", (name, path) => ProjectManager.AddLibraryReference(name, path)),
                1 => new FilePackages(this, ".csproj", (path, _) => ProjectManager.AddProjectReference(path)),
                2 => new IgdrasilPackages(this),
                3 => new NuGetPackages(this),
                // 4 => new NuGetPackages(this),
                _ => View.Content
            };
        }
    }
}
