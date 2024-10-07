using System.IO;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IgdrasilAuto.Editor.Assets;
using IgdrasilAuto.Editor.Tools;
using IgdrasilAuto.Editor.Tools.Packing;
using IgdrasilEditorLite.Tools.Building;
using IgdrasilEngine.Engine.Utils.ResourceTree;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using YamlDotNet.RepresentationModel;
using Image = Wpf.Ui.Controls.Image;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;

namespace IgdrasilEditorLite.Views.Pages;

public partial class AssetExplorerPage : Page
{
    private IReadOnlyResourceTree<AssetManager.Asset> _node = AssetManager.GetAssets();
    private AssetManager.Asset? _asset;
    private string _filepath;
    private string _filename;
    
    public ContextMenu AssetMenu { get; }

    public AssetExplorerPage()
    {
        DataContext = this;
        InitializeComponent();
        UpdateGrid();

        ContextMenu = new ContextMenu();
        BuildBasicMenu(ContextMenu);
        FileGrid.ContextMenu = ContextMenu;
        
        AssetMenu = new ContextMenu();
        BuildBasicMenu(AssetMenu);
        AssetMenu.Items.Add(new Separator());
        var delete = new MenuItem { Header = "Delete", };
        delete.Click += (_, _) =>
        {
            
            // File.Delete(AssetManager.FromAssetPath(_node.GetPath()));
        };
        AssetMenu.Items.Add(delete);
        
        
        FileTree.ItemsSource = FillTree(AssetManager.GetAssets());
    }

    private void BuildBasicMenu(ContextMenu menu)
    {
        var add = new MenuItem { Header = "Add", };
        // add.Click += (_, _) =>
        // {
        //     File.Create()
        // };
        menu.Items.Add(add);
    }

    private IEnumerable<object> FillTree(IReadOnlyResourceTree<AssetManager.Asset> node)
    {
        var items = new List<TreeViewItem>();
        foreach (var key in node.Keys)
        {
            var item = new TreeViewItem
            {
                Header = key,
                Icon = new SymbolIcon
                {
                    Symbol = node.ContainsValue(key) ? SymbolRegular.Document24 : SymbolRegular.Folder24
                },
                ItemsSource = FillTree(node.GetBranch(key)),
                ContextMenu = AssetMenu
            };
            item.Selected += (_, _) =>
            {
                _node = node.GetBranch(key);
                UpdateGrid();

                if (!node.ContainsValue(key)) return;
                _asset = _node.Value;
                _filename = key;
                _filepath = AssetManager.FromAssetPath(_node.GetPath());
                UpdateAssetInspector();
            };
            items.Add(item);
        }
        if (node.Value != null)
        {
            if (!node.Value.Properties.Children.ContainsKey("Type"))
                node.Value.Properties.Add("Type", "Text");
            var type = node.Value.Properties["Type"] as YamlScalarNode;
            var item = new TreeViewItem
            {
                Header = type?.Value ?? "Unknown",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Document24 },
                ContextMenu = AssetMenu
            };
            item.Selected += (_, _) =>
            {
                _asset = node.Value;
                var parent = node.Parent;
                _filename = parent == null ? "Unnamed" : parent.Keys.First(path => parent.GetBranch(path) == node);
                _filepath = AssetManager.FromAssetPath(node.GetPath());
                UpdateAssetInspector();
            };
            items.Add(item);
        }
        return items;
    }

    private void FileCell_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed
            || e.RightButton == MouseButtonState.Pressed) return;
        var grid = sender as Grid;
        var index = FileGrid.Items.IndexOf(grid.Tag);
        if (index < 0) return;
        if (index < _node.Keys.Count())
        {
            var node = _node;
            var path = _node.Keys.ElementAt(index);
            _node = _node.GetBranch(path);
            UpdateGrid();
            if (!node.ContainsValue(path)) return;
        }
        _asset = _node.Value;
        var parent = _node.Parent;
        _filename = parent == null ? "Unnamed" : parent.Keys.First(path => parent.GetBranch(path) == _node);
        _filepath = AssetManager.FromAssetPath(_node.GetPath());
        UpdateAssetInspector();
    }

    private void UpdateGrid()
    {
        var list = _node.Keys.Select(key => new FileCell
        {
            Title = key,
            Image = new SymbolIcon
            {
                Symbol = _node.ContainsValue(key) ? SymbolRegular.Document24 : SymbolRegular.Folder24
            },
            Menu = AssetMenu
        });
        if (_node.Value != null)
        {
            var node = _node.Value.Properties["Type"] as YamlScalarNode;
            list = list.Append(new FileCell
            {
                Title = node?.Value ?? "Unknown",
                Image = new SymbolIcon { Symbol = SymbolRegular.Document24 },
                Menu = AssetMenu
            });
        }
        FileGrid.ItemsSource = list;
    }

    private void UpdateAssetInspector()
    {
        AssetInspector.Children.Clear();
        
        var container = new Border
        {
            Margin = new Thickness(10)
        };
        Grid.SetRow(container, AssetInspector.RowDefinitions.Count);
        Grid.SetColumnSpan(container, 2);
        AssetInspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        AssetInspector.Children.Add(container);

        
        var title = new TextBlock
        {
            Text = _filename,
             FontSize = 20,
             Foreground = Brushes.White,
             HorizontalAlignment = HorizontalAlignment.Center,
             Margin = new Thickness(10)
        };
        Grid.SetRow(title, AssetInspector.RowDefinitions.Count);
        Grid.SetColumnSpan(title, 2);
        AssetInspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        AssetInspector.Children.Add(title);
        
        var type = (_asset?.Properties["Type"] as YamlScalarNode)?.Value ?? "Text";
        var typeField = new ComboBox
        {
            SelectedValue = type,
            ItemsSource = new[]{ "Container", "Audio", "Shader", "Compiled Shader", "Image", "Text", "Binary" },
            IsReadOnly = true,
            Margin = new Thickness(10)
        };
        typeField.SelectionChanged += (_, _) =>
        {
            if (_asset == null) return;
            _asset.Properties.Children["Type"] = (string)typeField.SelectedValue;
            UpdateGrid();
            UpdateAssetInspector();
            ProjectManager.Save();
        };
        CreateField("Type", typeField);

        switch (type)
        {
            case "Container":
            {
                container.Child = new SymbolIcon
                {
                    Symbol = SymbolRegular.Archive24, 
                    Foreground = Brushes.White
                };
                
                if (!_asset.Properties.Children.ContainsKey("Serializer"))
                    _asset.Properties.Add("Serializer", "YAML");
                var serializerField = new ComboBox
                {
                    SelectedValue = (_asset?.Properties["Serializer"] as YamlScalarNode)?.Value ?? "YAML",
                    ItemsSource = new[]{ "YAML", "JSON", "XML", "Binary" },
                    IsReadOnly = true,
                    Margin = new Thickness(10)
                };
                serializerField.SelectionChanged += (_, _) =>
                {
                    if (_asset == null) return;
                    if (!_asset.Properties.Children.ContainsKey("Serializer"))
                        _asset.Properties.Add("Serializer", "YAML");
                    var old = _asset.Properties.Children["Serializer"];
                    try
                    {
                        var bundle = AssetPacker.GetAssetBundleSerializer(_asset.Properties)
                            .Deserialize(File.ReadAllBytes(_filepath));

                        _asset.Properties.Children["Serializer"] = (string)serializerField.SelectedValue;
                        File.WriteAllBytes(_filepath,
                            AssetPacker.GetAssetBundleSerializer(_asset.Properties).Serialize(bundle));
                        bundle.Clear();
                        ProjectManager.Save();
                    }
                    catch
                    {
                        _asset.Properties.Children["Serializer"] = old;
                    }
                };
                CreateField("Serializer", serializerField);
                break;
            }
            case "Image":
            {
                try
                {
                    var bitmap = new BitmapImage();
                    using (var stream = new FileStream(_filepath, FileMode.Open))
                    {
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = stream;
                        bitmap.EndInit();
                        bitmap.Freeze();
                    }

                    var image = new Image { Source = bitmap };
                    RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);
                    container.Child = image;
                }
                catch
                {
                    container.Child = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Image24, 
                        Foreground = Brushes.White
                    };
                }

                if (!_asset.Properties.Children.ContainsKey("Codec"))
                    _asset.Properties.Add("Codec", ImageAsset.Codec.PNG.ToString());
                
                var codecField = new ComboBox
                {
                    SelectedValue = (_asset?.Properties["Codec"] as YamlScalarNode)?.Value ?? ImageAsset.Codec.PNG.ToString(),
                    ItemsSource = Enum.GetNames(typeof(ImageAsset.Codec)),
                    IsReadOnly = true,
                    Margin = new Thickness(10)
                };
                codecField.SelectionChanged += (_, _) =>
                {
                    if (_asset == null) return;
                    if (!_asset.Properties.Children.ContainsKey("Codec"))
                        _asset.Properties.Add("Codec", "PNG");
                    _asset.Properties.Children["Codec"] = (string)codecField.SelectedValue;
                    ProjectManager.Save();
                    UpdateAssetInspector();
                };
                CreateField("Codec", codecField);

                var codec = (_asset?.Properties["Codec"] as YamlScalarNode)?.Value;
                switch (codec)
                {
                    case "NIC":
                    {
                        if (!_asset.Properties.Children.ContainsKey(codec))
                            _asset.Properties.Add(codec, new YamlSequenceNode());
                        var data = _asset.Properties[codec] as YamlSequenceNode;
                        while (data.Children.Count < 4) data.Add("4");
                        var alphaBits = new NumberBox
                        {
                            Value = data.Children.Count != 0 ? int.Parse((data[0] as YamlScalarNode).Value) : 4,
                            Margin = new Thickness(10)
                        };
                        alphaBits.SelectionChanged += (_, _) =>
                        {
                            data.Children[0] = ((int)alphaBits.Value).ToString();
                            ProjectManager.Save();
                        };
                        CreateField("Alpha Bits", alphaBits);

                        var alphaMulBits = new NumberBox
                        {
                            Value = data.Children.Count != 0 ? int.Parse((data[1] as YamlScalarNode).Value) : 2,
                            Margin = new Thickness(10)
                        };
                        alphaMulBits.SelectionChanged += (_, _) =>
                        {
                            data.Children[1] = ((int)alphaMulBits.Value).ToString();
                            ProjectManager.Save();
                        };
                        CreateField("Alpha Multiplier", alphaMulBits);

                        var colorBits = new NumberBox
                        {
                            Value = data.Children.Count != 0 ? int.Parse((data[2] as YamlScalarNode).Value) : 4,
                            Margin = new Thickness(10)
                        };
                        colorBits.SelectionChanged += (_, _) =>
                        {
                            data.Children[2] = ((int)colorBits.Value).ToString();
                            ProjectManager.Save();
                        };
                        CreateField("Color Bits", colorBits);

                        var lumBits = new NumberBox
                        {
                            Value = data.Children.Count != 0 ? int.Parse((data[3] as YamlScalarNode).Value) : 6,
                            Margin = new Thickness(10)
                        };
                        lumBits.SelectionChanged += (_, _) =>
                        {
                            data.Children[3] = ((int)lumBits.Value).ToString();
                            ProjectManager.Save();
                        };
                        CreateField("Luminance Bits", lumBits);
                        break;
                    }
                    case "JPEG":
                    {
                        if (!_asset.Properties.Children.ContainsKey(codec))
                            _asset.Properties.Add(codec, new YamlSequenceNode());
                        var data = _asset.Properties[codec] as YamlSequenceNode;
                        while (data.Children.Count < 1) data.Add("1");
                        var quality = new NumberBox
                        {
                            Value = data.Children.Count != 0 ? int.Parse((data[0] as YamlScalarNode).Value) : 1,
                            Margin = new Thickness(10)
                        };
                        quality.SelectionChanged += (_, _) =>
                        {
                            data.Children[0] = ((int)quality.Value).ToString();
                            ProjectManager.Save();
                        };
                        CreateField("Quality", quality);
                        break;
                    }
                }

                break;
            }
            case "Audio":
            {  
                container.Child = new SymbolIcon
                {
                    Symbol = SymbolRegular.SoundWaveCircle24, 
                    Foreground = Brushes.White
                };
                
                if (!_asset.Properties.Children.ContainsKey("Codec"))
                    _asset.Properties.Add("Codec", AudioAsset.Codec.WAV.ToString());
                var codecField = new ComboBox
                {
                    SelectedValue = (_asset?.Properties["Codec"] as YamlScalarNode)?.Value ?? AudioAsset.Codec.WAV.ToString(),
                    ItemsSource = Enum.GetNames(typeof(AudioAsset.Codec)),
                    IsReadOnly = true,
                    Margin = new Thickness(10)
                };
                codecField.SelectionChanged += (_, _) =>
                {
                    if (_asset == null) return;
                    if (!_asset.Properties.Children.ContainsKey("Codec"))
                        _asset.Properties.Add("Codec", "WAV");
                    _asset.Properties.Children["Codec"] = (string)codecField.SelectedValue;
                    ProjectManager.Save();
                    switch (_asset.Properties.Children["Codec"])
                    {
                        
                    }
                };
                CreateField("Codec", codecField);
                break;
            }
            case "Shader":
            case "Compiled Shader":
            {
                container.Child = new SymbolIcon
                {
                    Symbol = SymbolRegular.Document24, 
                    Foreground = Brushes.White
                };
                break;
            }
        }
    }

    private void CreateField(string name, UIElement content)
    {
        var label = new TextBlock
        {
            Text = name,
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10)
        };
        Grid.SetRow(label, AssetInspector.RowDefinitions.Count);
        AssetInspector.Children.Add(label);
        
        Grid.SetRow(content, AssetInspector.RowDefinitions.Count);
        Grid.SetColumn(content, 1);
        AssetInspector.Children.Add(content);
        AssetInspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (_node.Parent == null) return;
        _node = _node.Parent;
        UpdateGrid();
    }

    public class FileCell
    {
        public string Title { get; set; } = "";
        public object Image { get; set; }
        public ContextMenu Menu { get; set; }
    }

    private void FileCell_OnContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        throw new NotImplementedException();
    }
}