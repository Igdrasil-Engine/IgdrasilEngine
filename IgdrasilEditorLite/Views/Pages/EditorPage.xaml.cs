using System.IO;
using System.Windows.Controls;
using System.Windows.Forms.VisualStyles;
using IgdrasilAuto.Editor.Assets;
using IgdrasilAuto.Editor.Tools;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Helpers.ContextMenus;
using IgdrasilEditorLite.Models;
using IgdrasilEditorLite.Views.Dialogs;
using Wpf.Ui.Controls;
using YamlDotNet.RepresentationModel;
using Image = Wpf.Ui.Controls.Image;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;
using IgdrasilEditorLite.Views.Elements;
using IgdrasilEditorLite.Views.Elements.Editor;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Localization;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Button = Wpf.Ui.Controls.Button;
using ComboBox = System.Windows.Controls.ComboBox;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using Transform = IgdrasilEngine.Engine.Physics.Components.Transform;
using VerticalAlignment = System.Windows.VerticalAlignment;

namespace IgdrasilEditorLite.Views.Pages
{
    public partial class EditorPage : Page
    {
        private string _path = "";
        private AssetManager.Asset? _asset = null;
        private string _filepath = "";
        private string _filename = "";

        private readonly List<EditorControl> _controls = new();

        public EditorPage()
        {
            DataContext = this;
            InitializeComponent();
            SetupMenu();

            UpdateGrid();
            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
        }

        private void SetupMenu()
        {
            FileGrid.ContextMenu = ContextMenuFactory.Create("file_grid", (tag, content) => {
                switch (tag)
                {
                    case "add_folder":
                    {
                        var path = AssetManager.FromAssetPath(
                            _path == "" ? $"{content}" : $"{_path}/{content}");
                        Directory.CreateDirectory(path);

                        UpdateGrid();
                        FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                        break;
                    }
                    case "add_file":
                    {
                        using var stream = new MemoryStream((byte[]) content);
                        using var reader = new BinaryReader(stream);
                        var path = AssetManager.FromAssetPath(
                            (_path == "" ? "" : $"{_path}/") + $"{reader.ReadString()}");
                        File.WriteAllBytes(path, reader.ReadBytes(reader.ReadInt32()));
                        AssetManager.AddAsset(path, Guid.Parse(reader.ReadString()));
                        
                        UpdateGrid();
                        FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                        break;
                    }
                }
            }, tag => tag is "add_folder" or "add_file");
            FileTree.ContextMenu = ContextMenuFactory.Create("file_tree", (tag, content) =>
            {
                switch (tag)
                {
                    case "add_folder":
                    {
                        Directory.CreateDirectory($"{AssetManager.AssetDir}/{content}");

                        UpdateGrid();
                        FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                        break;
                    }
                    case "add_file":
                    {
                        using var stream = new MemoryStream((byte[]) content);
                        using var reader = new BinaryReader(stream);
                        var path = $"{AssetManager.AssetDir}/{reader.ReadString()}";
                        File.WriteAllBytes(path, reader.ReadBytes(reader.ReadInt32()));
                        AssetManager.AddAsset(path, Guid.Parse(reader.ReadString()));
                        
                        UpdateGrid();
                        FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                        break;
                    }
                }
            }, tag => tag is "add_folder" or "add_file");
        }

        private void UpdateTabViewer()
        {
            TabViewer.ItemsSource = _controls.Select(control =>
            {
                var rel = AssetManager.ToAssetPath(control.Path);
                var asset = AssetPacker.GetAsset(rel, out var name);
                if (asset?.GetType() == typeof(AssetBundle))
                {
                    var guid = AssetManager.GetGuid(rel);
                    if (guid.HasValue)
                        try { asset = ((AssetBundle)asset).Deserialize(guid.Value); } catch { }
                }
                
                return new DataComponent {
                    Title = name,
                    Image = new SymbolIcon
                    {
                        Symbol = asset switch
                        {
                            Scene => SymbolRegular.Collections24,
                            LocalizationTable => SymbolRegular.Table24,
                            AssetBundle => SymbolRegular.Archive24,
                            ImageAsset => SymbolRegular.Image24,
                            ShaderProgram or null => SymbolRegular.Code24,
                            _ => SymbolRegular.Document24
                        }
                    }
                };
            }).ToList();
        }

        private List<TreeViewItem> FillTree(string path)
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
                    IsSelected = _path == AssetManager.ToAssetPath(dir),
                    ContextMenu = ContextMenuFactory.Create(dir, (tag, content) => {
                    
                        switch (tag)
                        {
                            case "add_folder":
                            {
                                Directory.CreateDirectory($"{dir}/{content}");

                                UpdateGrid();
                                FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                                break;
                            }
                            case "add_file":
                            {
                                using var stream = new MemoryStream((byte[]) content);
                                using var reader = new BinaryReader(stream);
                                var path = $"{dir}/{reader.ReadString()}";
                                File.WriteAllBytes(path, reader.ReadBytes(reader.ReadInt32()));
                                AssetManager.AddAsset(path, Guid.Parse(reader.ReadString()));
                        
                                UpdateGrid();
                                FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                                break;
                            }
                            case "remove":
                            {
                                Directory.Delete(dir, true);

                                UpdateGrid();
                                FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                                break;
                            }
                        }
                    }, tag => tag is "add_folder" or "add_file" or "remove")
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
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
                    },
                    IsSelected = _path == AssetManager.ToAssetPath(file),
                    ContextMenu = ContextMenuFactory.Create(fileName, (tag, content) => {
                    
                        switch (tag)
                        {
                            case "add_folder":
                            {
                                Directory.CreateDirectory($"{Path.GetDirectoryName(file)}/{content}");

                                UpdateGrid();
                                FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                                break;
                            }
                            case "add_file":
                            {
                                using var stream = new MemoryStream((byte[]) content);
                                using var reader = new BinaryReader(stream);
                                var path = $"{Path.GetDirectoryName(file)}/{reader.ReadString()}";
                                File.WriteAllBytes(path, reader.ReadBytes(reader.ReadInt32()));
                                AssetManager.AddAsset(path, Guid.Parse(reader.ReadString()));
                        
                                UpdateGrid();
                                FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                                break;
                            }
                            case "remove":
                            {
                                File.Delete(file);

                                UpdateGrid();
                                FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                                break;
                            }
                        }
                    }, tag => tag is "add_folder" or "add_file" or "remove")
                };
                item.Selected += (_, _) =>
                {
                    _asset = AssetManager.GetAssets()[AssetManager.ToAssetPath(file)];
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
            var fsPath = AssetManager.FromAssetPath(_path);
            while (!Directory.Exists(fsPath))
            {
                var index = _path.LastIndexOf('\\');
                _path = _path[..(index == -1 ? 0 : index)];
                fsPath = AssetManager.FromAssetPath(_path);
            }
            var directories = Directory.GetDirectories(fsPath);
            var list = directories.Select(dir => {
                var component = new DataComponent
                {
                    Title = dir[(dir.LastIndexOf('\\') + 1)..],
                    Image = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Folder24
                    }
                };
                component.Menu = ContextMenuFactory.Create(component, (tag, content) =>
                {
                    switch (tag)
                    {
                        case "add_folder":
                        {
                            var path = AssetManager.FromAssetPath(
                                _path == "" ? $"{content}" : $"{_path}/{content}");
                            Directory.CreateDirectory(path);

                            UpdateGrid();
                            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                            break;
                        }
                        case "add_file":
                        {
                            using var stream = new MemoryStream((byte[]) content);
                            using var reader = new BinaryReader(stream);
                            var path = AssetManager.FromAssetPath(
                                (_path == "" ? "" : $"{_path}/") + $"{reader.ReadString()}");
                            File.WriteAllBytes(path, reader.ReadBytes(reader.ReadInt32()));
                            AssetManager.AddAsset(path, Guid.Parse(reader.ReadString()));
                        
                            UpdateGrid();
                            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                            break;
                        }
                        case "remove":
                        {
                            Directory.Delete(dir, true);

                            UpdateGrid();
                            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                            break;
                        }
                    }
                }, tag => tag is "add_folder" or "add_file" or "remove");
                return component;
            }).ToList();
            
            var files = Directory.GetFiles(fsPath);
            list.AddRange(files.Select(file =>
            {
                var component = new DataComponent
                {
                    Title = Path.GetFileName(file),
                    Image = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Document24
                    }
                };
                component.Menu = ContextMenuFactory.Create(component, (tag, content) => {
                    
                    switch (tag)
                    {
                        case "add_folder":
                        {
                            var path = AssetManager.FromAssetPath(
                                _path == "" ? $"{content}" : $"{_path}/{content}");
                            Directory.CreateDirectory(path);

                            UpdateGrid();
                            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                            break;
                        }
                        case "add_file":
                        {
                            using var stream = new MemoryStream((byte[]) content);
                            using var reader = new BinaryReader(stream);
                            var path = AssetManager.FromAssetPath(
                                (_path == "" ? "" : $"{_path}/") + $"{reader.ReadString()}");
                            File.WriteAllBytes(path, reader.ReadBytes(reader.ReadInt32()));
                            AssetManager.AddAsset(path, Guid.Parse(reader.ReadString()));
                        
                            UpdateGrid();
                            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                            break;
                        }
                        case "remove":
                        {
                            File.Delete(file);

                            UpdateGrid();
                            FileTree.ItemsSource = FillTree(AssetManager.AssetDir);
                            break;
                        }
                    }
                }, tag => tag is "add_folder" or "add_file" or "remove");
                return component;
            }));
            FileGrid.ItemsSource = list;
        }

        private void UpdateAssetInspector()
        {
            Inspector.Children.Clear();

            var container = new Border
            {
                Margin = new Thickness(10)
            };
            Grid.SetRow(container, Inspector.RowDefinitions.Count);
            Grid.SetColumnSpan(container, 2);
            Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            Inspector.Children.Add(container);


            var title = new TextBlock
            {
                Text = _filename,
                FontSize = 20,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10)
            };
            Grid.SetRow(title, Inspector.RowDefinitions.Count);
            Grid.SetColumnSpan(title, 2);
            Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            Inspector.Children.Add(title);

            var type = (_asset?.Properties["Type"] as YamlScalarNode)?.Value ?? "Text";
            var typeField = new ComboBox {
                SelectedValue = type,
                ItemsSource = new[] { "Container", "Audio", "Shader", "Compiled Shader", "Image", "Text", "Binary", "Code" },
                IsReadOnly = true,
                Margin = new Thickness(10)
            };
            typeField.SelectionChanged += (_, _) => {
                if (_asset == null) return;
                _asset.Properties.Children["Type"] = (string)typeField.SelectedValue;
                UpdateGrid();
                UpdateAssetInspector();
                UpdateTabViewer();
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

                    var serializer = (_asset?.Properties["Serializer"] as YamlScalarNode)?.Value ?? "YAML";
                    var serializers = new[] { "YAML", "JSON", "XML", "Binary", "Compressed", "Property" };
                    foreach (var value in serializers)
                        if (serializer.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                        {
                            serializer = value;
                            break;
                        }

                    var serializerField = new ComboBox
                    {
                        SelectedValue = serializer,
                        ItemsSource = serializers,
                        IsReadOnly = true,
                        Margin = new Thickness(10)
                    };
                    serializerField.SelectionChanged += (_, _) =>
                    {
                        if (_asset == null) return;
                        if (!_asset.Properties.Children.ContainsKey("Serializer"))
                            _asset.Properties.Add("Serializer", "YAML");
                        if ((_asset.Properties["Serializer"] as YamlScalarNode).Value == "Compressed")
                        { 
                            // TODO: Data
                            
                        }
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

                    var cdc = (_asset?.Properties["Codec"] as YamlScalarNode)?.Value ?? ImageAsset.Codec.PNG.ToString();
                    var codecs = Enum.GetNames(typeof(ImageAsset.Codec));
                    foreach (var value in codecs)
                        if (cdc.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                        {
                            cdc = value;
                            break;
                        }

                    var codecField = new ComboBox
                    {
                        SelectedValue = cdc,
                        ItemsSource = codecs,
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

                    var cdc = (_asset?.Properties["Codec"] as YamlScalarNode)?.Value ?? AudioAsset.Codec.WAV.ToString();
                    var codecs = Enum.GetNames(typeof(AudioAsset.Codec));
                    foreach (var value in codecs)
                        if (cdc.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                        {
                            cdc = value;
                            break;
                        }

                    var codecField = new ComboBox
                    {
                        SelectedValue = cdc,
                        ItemsSource = codecs,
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
                case "Text":
                case "Binary":
                    container.Child = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Document24,
                        Foreground = Brushes.White
                    };
                    break;
                case "Code":
                    container.Child = new SymbolIcon
                    {
                        Symbol = SymbolRegular.Code24,
                        Foreground = Brushes.White
                    };
                    break;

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
            Grid.SetRow(label, Inspector.RowDefinitions.Count);
            Inspector.Children.Add(label);

            Grid.SetRow(content, Inspector.RowDefinitions.Count);
            Grid.SetColumn(content, 1);
            Inspector.Children.Add(content);
            Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        }

        private void FileGrid_Select(object sender, MouseButtonEventArgs e)
        {
            var grid = sender as Grid;
            var index = FileGrid.Items.IndexOf(grid.Tag);
            if (index < 0) return;
            if (index >= FileGrid.Items.Count) return;
            
            _filename = ((DataComponent)FileGrid.Items[index]!).Title;
            var rel = Path.Join(_path, _filename);
            if (AssetManager.GetAssets().TryGetValue(rel, out _asset))
            {
                _filepath = AssetManager.FromAssetPath(rel);
                UpdateAssetInspector();
                if (e.ClickCount <= 1) return;
                var control = _controls.FirstOrDefault(c => c.Path == _filepath, null);
                if (control != null)
                {
                    TabViewer.SelectedIndex = _controls.IndexOf(control);
                    return;
                }
                
                var asset = AssetPacker.GetAsset(rel, out var name);
                if (asset?.GetType() == typeof(AssetBundle))
                {
                    var guid = AssetManager.GetGuid(rel);
                    if (guid.HasValue)
                        try { asset = ((AssetBundle)asset).Deserialize(guid.Value); } catch { }
                }
                
                control = asset switch
                {
                    Scene => new SceneEditor(Editor, Inspector, _filepath, name),
                    LocalizationTable => new LocalizationTableEditor(Editor, Inspector, _filepath),
                    AssetBundle => new AssetBundleEditor(Editor, Inspector, _filepath),
                    ImageAsset => new ImageEditor(Editor, Inspector, _filepath),
                    TextAsset => new TextEditor(Editor, Inspector, _filepath),
                    ShaderProgram or null => new CodeEditor(Editor, Inspector, _filepath),
                    _ => new HexEditor(Editor, Inspector, _filepath)
                };
                _controls.Add(control);
                UpdateTabViewer();
                TabViewer.SelectedIndex = _controls.Count - 1;
            }
            else
            {
                _path = rel;
                UpdateGrid();
            }
        }
        
        private void TabViewer_Select(object sender, SelectionChangedEventArgs args)
        { 
            var index = TabViewer.SelectedIndex;
            if (index < 0) return;
            
            (Editor.Content as EditorControl)?.OnHide();
            Editor.Content = _controls[index];
            _filepath = _controls[index].Path;
            _filename = Path.GetFileName(_filepath);
            _asset = AssetManager.GetAssets()[AssetManager.ToAssetPath(_filepath)];
            UpdateAssetInspector();
            _controls[index].OnShow();
        }

        private void TabViewer_Close(object sender, RoutedEventArgs routedEventArgs)
        {  
            var item = (System.Windows.Controls.Button) sender;
            var index = TabViewer.Items.IndexOf(item.Tag);
            if (index < 0) return;
            if (index >= TabViewer.Items.Count) return;
            if (ReferenceEquals(Editor.Content, _controls[index]))
            {
                (Editor.Content as EditorControl)?.OnHide();
                (Editor.Content as EditorControl)?.OnClose();
                Editor.Content = null;
            }
            _controls.RemoveAt(index);
            UpdateTabViewer();
        }

        public class DataComponent
        {
            public string Title { get; set; } = "";
            public object Image { get; set; }
            public ContextMenu? Menu { get; set; }
        }
    }
}
