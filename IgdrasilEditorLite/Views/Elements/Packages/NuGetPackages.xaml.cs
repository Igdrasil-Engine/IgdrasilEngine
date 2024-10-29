using System.Collections;
using System.IO;
using System.IO.Packaging;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Threading;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Helpers.Converters;
using IgdrasilEditorLite.Views.Dialogs;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Packaging.Core;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using ListView = Wpf.Ui.Controls.ListView;
using ProjectManager = IgdrasilEngineEditorUtilities.Tools.Building.ProjectManager;

namespace IgdrasilEditorLite.Views.Elements.Packages;

public partial class NuGetPackages
{
    private readonly SourceRepository _repository;
    private IEnumerable<PackageState> _packages = [];
    private readonly string _nugetCachePath;
    public NuGetPackages(PackageDialog dialog, string server = "https://api.nuget.org/v3/index.json") : base(dialog)
    {
        InitializeComponent();
        _repository = Repository.Factory.GetCoreV3(server);
        _nugetCachePath = SettingsUtility.GetGlobalPackagesFolder(Settings.LoadDefaultSettings(null));
       
        PackageView.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("Packages")
        {
            Source = this,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });
        
        Task.Run(async () => await LoadPackagesAsync());
    }
    private async void SearchQueryChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox box) return;
        await LoadPackagesAsync(box.Text);
    }

    private async Task LoadPackagesAsync(string searchQuery = "")
    {
        var targetFramework = ProjectManager.Project?.GetPropertyValue("TargetFramework");
        
        var searchResource = await _repository.GetResourceAsync<PackageSearchResource>();
        var logger = NullLogger.Instance;
        
        var searchFilter = new SearchFilter(includePrerelease: false)
        {
            SupportedFrameworks = !string.IsNullOrEmpty(targetFramework) ? [ targetFramework ] : null
        };
        var packages = await searchResource.SearchAsync(searchQuery, searchFilter, 0, 20, logger, CancellationToken.None);
        
        var projectNuget = ProjectManager.NuGetPackages;
        _packages = packages.Select(metadata =>
        {
            var state = new PackageState(
                metadata,
                projectNuget.Contains(metadata.Identity.Id)
            );
            state.GetVersions(_nugetCachePath);
            return state;
        });
        Dispatcher.Invoke(() => PackageView.ItemsSource = _packages);
    }

    private async Task DownloadPackageAsync(PackageState state)
    {
        if (state.Version.Loaded) return;
        var id = state.Metadata.Identity.Id;
        var version = state.Version.Info.Version;
        var downloadResource = await _repository.GetResourceAsync<DownloadResource>();
        var cacheContext = new SourceCacheContext();
        var logger = NullLogger.Instance;

        var downloadResult = await downloadResource.GetDownloadResourceResultAsync(
            new PackageIdentity(id, version),
            new PackageDownloadContext(cacheContext),
            _nugetCachePath,
            logger,
            CancellationToken.None);

        if (downloadResult.Status == DownloadResourceResultStatus.Available)
        {
            var packageFilePath = Path.Combine(_nugetCachePath, $"{id}/{version}/{id}.{version}.nupkg");
            try
            {
                await using var fileStream =
                    new FileStream(packageFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
                await downloadResult.PackageStream.CopyToAsync(fileStream);
            } catch { }

            Console.WriteLine($"Package {id} v{version} downloaded to cache.");
            
            state.Version.Loaded = true;
            UpdateInspector(state);
        }
        else Console.WriteLine($"Package {id} v{version} is not available.");
        
    }

    private void PackageView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PackageView.SelectedValue is not PackageState state) return;
        UpdateInspector(state);
    }

    private void UpdateInspector(PackageState state)
    {
        var grid = Dialog.Inspector;
        grid.RowDefinitions.Clear();
        grid.Children.Clear();
        
        var title = new TextBlock
        {
            Text = state.Metadata.Title,
            FontSize = 20
        };
        Grid.SetRow(title, grid.RowDefinitions.Count);
        grid.Children.Add(title);
        grid.RowDefinitions.Add(new RowDefinition{ Height = new GridLength(1, GridUnitType.Auto) });
        
        var description = new TextBlock
        {
            Text = state.Metadata.Description,
            TextWrapping = TextWrapping.Wrap
        };
        Grid.SetRow(description, grid.RowDefinitions.Count);
        grid.Children.Add(description);
        grid.RowDefinitions.Add(new RowDefinition{ Height = new GridLength(1, GridUnitType.Auto) });
        
        
        var versionTitle = new TextBlock
        {
            Text = "Versions",
            TextAlignment = TextAlignment.Center
        };
        Grid.SetRow(versionTitle, grid.RowDefinitions.Count);
        grid.Children.Add(versionTitle);
        grid.RowDefinitions.Add(new RowDefinition{ Height = new GridLength(1, GridUnitType.Auto) });

        var template = TemplateGenerator.CreateDataTemplate(() => {
            var cell = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                }
            };
            cell.SetBinding(OpacityProperty, new Binding("Loaded")
            {
                Converter = new ReplacementConverter(),
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                ConverterParameter = "{ \"True\":1, \"False\":0.5 }"
            });
            
            var version = new TextBlock{ TextAlignment = TextAlignment.Left };
            version.SetBinding(TextBlock.TextProperty, new Binding("Info.Version") { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            Grid.SetColumn(version, 0);
            cell.Children.Add(version);
            
            var count = new TextBlock{ TextAlignment = TextAlignment.Right };
            count.SetBinding(TextBlock.TextProperty, new Binding("Info.DownloadCount") { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            Grid.SetColumn(count, 1);
            cell.Children.Add(count);
            
            return cell;
        });
        var versions = new ListView
        {
            ItemTemplate = template,
            ItemsSource = state.Versions
        };
        Grid.SetRow(versions, grid.RowDefinitions.Count);
        grid.Children.Add(versions);
        grid.RowDefinitions.Add(new RowDefinition{ Height = new GridLength(1, GridUnitType.Auto) });
    }

    private async void EnablePackage(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox box) return;
        if (box.Tag is not PackageState state) return;
        await DownloadPackageAsync(state);
        
        
        ProjectManager.AddNugetPackage(state.Metadata.Identity.Id, state.Version.Info.Version.ToString());
    }

    private void DisablePackage(object sender, RoutedEventArgs e)
    {  
        if (sender is not CheckBox box) return;
        if (box.Tag is not PackageState state) return;
        ProjectManager.RemovePackage(new ProjectManager.PackageInfo("PackageReference", state.Metadata.Identity.Id));
    }

    private void SelectVersion(object sender, SelectionChangedEventArgs e)
    {
        if (sender is not ComboBox box) return;
        if (box.Tag is not PackageState state) return;
        box.ItemsSource = state.Versions;
        state.Version = (VersionState) box.SelectedValue;
    }
}
public class PackageState(IPackageSearchMetadata metadata, bool state)
{
    public IPackageSearchMetadata Metadata { get; } = metadata;
    public bool State { get; } = state;
    public IEnumerable<VersionState> Versions { get; private set; } = [];
    public VersionState Version { get; set; }

    public async void GetVersions(string nugetCachePath)
    {
        
        Versions = (await Metadata.GetVersionsAsync()).Reverse().Select(info =>
        {
            var packageFilePath = Path.Combine(nugetCachePath, $"{Metadata.Identity.Id}/{info.Version}/{Metadata.Identity.Id}.{info.Version}.nupkg");
            return new VersionState(info, Path.Exists(packageFilePath));
        });
        Version = Versions.First();
    }
}
public class VersionState(VersionInfo info, bool loaded)
{
    public VersionInfo Info { get; } = info;
    public bool Loaded { get; set; } = loaded;
}