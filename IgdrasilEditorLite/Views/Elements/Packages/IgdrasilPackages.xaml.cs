using System.Windows.Controls;
using System.Windows.Data;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEngineEditorUtilities.Tools.Building;
using IgdrasilEngineEditorUtilities.Tools.Engine;

namespace IgdrasilEditorLite.Views.Elements.Packages;

public partial class IgdrasilPackages
{
    public IgdrasilPackages(PackageDialog dialog) : base(dialog)
    {
        InitializeComponent();
        Packages.ItemsSource = ProjectManager.EngineVersion?.Packages.Select(package => 
            new PackageState(package, ProjectManager.LibraryPackages.Contains(package.Name)));
    }

    private void EnableLibrary(object sender, RoutedEventArgs e)
    {
        if (((CheckBox)sender).Tag is not string name) return;
        ProjectManager.AddEnginePackage(name);
    }
    private void DisableLibrary(object sender, RoutedEventArgs e)
    {
        if (((CheckBox)sender).Tag is not string name) return;
        ProjectManager.RemovePackage(new ProjectManager.PackageInfo("Reference", name));
    }

    private class PackageState(EngineVersionData.EnginePackageInfo info, bool state)
    {
        public EngineVersionData.EnginePackageInfo Info { get; } = info;
        public bool State { get; } = state;
    }

    private void Packages_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Packages.SelectedValue is not PackageState state) return;
        UpdateInspector(state.Info);
    }

    private void UpdateInspector(EngineVersionData.EnginePackageInfo info)
    {
        var grid = Dialog.Inspector;
        grid.RowDefinitions.Clear();
        grid.Children.Clear();
        
        var title = new TextBlock
        {
            Text = info.Name,
            FontSize = 20
        };
        Grid.SetRow(title, grid.RowDefinitions.Count);
        grid.Children.Add(title);
        grid.RowDefinitions.Add(new RowDefinition{ Height = new GridLength(1, GridUnitType.Auto) });
        
        var description = new TextBlock
        {
            Text = info.Description,
            TextWrapping = TextWrapping.Wrap
        };
        Grid.SetRow(description, grid.RowDefinitions.Count);
        grid.Children.Add(description);
        grid.RowDefinitions.Add(new RowDefinition{ Height = new GridLength(1, GridUnitType.Auto) });
    }
}