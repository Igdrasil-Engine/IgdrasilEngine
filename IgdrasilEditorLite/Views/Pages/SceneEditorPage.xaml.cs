using System.IO;
using System.Windows.Controls;
using IgdrasilAuto.Editor.Assets;
using IgdrasilAuto.Editor.Tools.Packing;
using IgdrasilAuto.Editor.Tools;
using IgdrasilEditorLite.Tools.Building;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using IgdrasilEditorLite.Models;
using IgdrasilEditorLite.Views.Dialogs;
using Wpf.Ui.Controls;
using YamlDotNet.RepresentationModel;
using Image = Wpf.Ui.Controls.Image;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;
using IgdrasilEditorLite.Views.Elements;
using IgdrasilEngine.Engine.Localization;
using IgdrasilEngine.Engine.SceneManagement;
using ComboBox = System.Windows.Controls.ComboBox;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;

namespace IgdrasilEditorLite.Views.Pages
{
    public partial class SceneEditorPage : Page
    {
        private string _path = "";
        private AssetManager.Asset? _asset = null;
        private string _filepath = "";
        private string _filename = "";

        private readonly List<FileControl> _controls = new();

        public SceneEditorPage()
        {
            DataContext = this;
            InitializeComponent();
            SetupGridMenu();

            UpdateGrid();
            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
        }

        private void SetupGridMenu()
        {
            var menu = new ContextMenu();

            var addFolder = new MenuItem
            {
                Header = "Add Folder",
                Icon = new SymbolIcon { Symbol = SymbolRegular.FolderAdd24 }
            };
            addFolder.Click += (_, _) => {
                var dialog = new NamingDialog("Set Folder Name");
                if (dialog.ShowDialog() != true) return;
                if (!dialog.Name.Contains('/') && !dialog.Name.Contains('\\'))
                {
                    Directory.CreateDirectory(AssetManager.FromAssetPath(
                        _path == "" ? dialog.SelectedName : $"{_path}/{dialog.SelectedName}"));
                    
                    UpdateGrid();
                    FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                }
                else
                    MessageBox.Show(
                        "Folder naming error!", 
                        "Error", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Error
                    );
            };
            menu.Items.Add(addFolder);
            
            var addScene = new MenuItem
            {
                Header = "Add Scene",
                Icon = new SymbolIcon { Symbol = SymbolRegular.CollectionsAdd24 }
            };
            addScene.Click += (_, _) => {
                var dialog = new NamingDialog("Set Scene Name");
                if (dialog.ShowDialog() != true) return;
                if (!dialog.Name.Contains('/') && !dialog.Name.Contains('\\'))
                {
                    // TODO: Create Scene
                    
                    UpdateGrid();
                    FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                }
                else
                    MessageBox.Show(
                        "Scene naming error!", 
                        "Error", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Error
                    );
            };
            menu.Items.Add(addScene);
            
            FileGrid.ContextMenu = menu;
        }

        private void UpdateSelector()
        {
            var items = new List<MenuItem>();
            _controls.ForEach(control =>
            {
                var path = AssetManager.ToAssetPath(control.Path);
                var item = new MenuItem
                {
                    Name = path[int.Max(0, path.Length - 15)..]
                };
                item.Click += (o, e) =>
                {
                    Editor.Content = control;
                };
                items.Add(item);
            });
            Selector.ItemsSource = items;
        }

        private IEnumerable<object> FillTree(string path)
        {
            var items = new List<TreeViewItem>();
            var directories = Directory.GetDirectories(path);
            foreach (var dir in directories)
            {
                var item = new TreeViewItem
                {
                    Header = dir[(dir.LastIndexOf('\\') + 1)..],
                    Icon = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Folder24
                    },
                    ItemsSource = FillTree(dir),
                    // ContextMenu = _treeMenu
                };
                item.Selected += (_, _) =>
                {
                    _path = AssetManager.ToAssetPath(dir);
                    UpdateGrid();
                };
                items.Add(item);
            }

            var files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);
                var item = new TreeViewItem
                {
                    Header = fileName,
                    Icon = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Folder24
                    }
                };
                item.Selected += (_, _) =>
                {
                    _asset = AssetManager.GetAssets()[file];
                    _filename = fileName;
                    _filepath = file;
                    UpdateAssetInspector();
                };
                items.Add(item);
            }
            
            return items;
        }

        private void UpdateGrid()
        {
            var directories = Directory.GetDirectories(AssetManager.FromAssetPath(_path));
            var list = directories.Select(dir => new FileCell
            {
                Title = dir[(dir.LastIndexOf('\\') + 1)..],
                Image = new SymbolIcon
                {
                    Symbol = SymbolRegular.Folder24
                },
                // Menu = _gridCellMenu
            }).ToList();
            
            var files = Directory.GetFiles(AssetManager.FromAssetPath(_path));

            list.AddRange(files.Select(file => new FileCell
            {
                Title = Path.GetFileName(file),
                Image = new SymbolIcon
                {
                    Symbol = SymbolRegular.Document24
                },
                // Menu = _gridCellMenu
            }));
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
                ItemsSource = new[] { "Container", "Audio", "Shader", "Compiled Shader", "Image", "Text", "Binary" },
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
                            ItemsSource = new[] { "YAML", "JSON", "XML", "Binary" },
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

        private void FileCell_OnMouseLeftDown(object sender, MouseButtonEventArgs e)
        {
            var grid = sender as Grid;
            var index = FileGrid.Items.IndexOf(grid.Tag);
            if (index < 0) return;
            if (index >= FileGrid.Items.Count) return;
            
            _filename = ((FileCell)FileGrid.Items[index]!).Title;
            var rel = _path == "" ? $"{_filename}" : $"{_path}/{_filename}";
            if (AssetManager.GetAssets().TryGetValue(rel, out _asset))
            {
                _filepath = AssetManager.FromAssetPath(rel);
                UpdateAssetInspector();
                
                if (e.ClickCount <= 1) return;
                var asset = AssetPacker.GetAsset(rel);

                FileControl control = asset switch
                {
                    Scene => new SceneEditor(rel),
                    LocalizationTable => new LocalizationTableEditor(rel),
                    ImageAsset => new ImageEditor(rel),
                    TextAsset => new TextEditor(rel),
                    ShaderProgram or null => new CodeEditor(rel),
                    _ => new HexEditor(rel)
                };
                Editor.Content = control;
                _controls.Add(control);
                UpdateSelector();
            }
            else
            {
                _path = rel;
                UpdateGrid();
            }
        }


        public class FileCell
        {
            public string Title { get; set; } = "";
            public object Image { get; set; }
            public ContextMenu Menu { get; set; }
        }
    }
}
