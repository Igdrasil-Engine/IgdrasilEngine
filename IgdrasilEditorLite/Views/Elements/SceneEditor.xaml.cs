using System.Globalization;
using System.Reflection;
using System.Windows.Controls;
using System.Windows.Media;
using IgdrasilEditorLite.Models;
using IgdrasilEditorLite.Tools.Utils;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TextBox = Wpf.Ui.Controls.TextBox;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;

namespace IgdrasilEditorLite.Views.Elements
{
    public partial class SceneEditor : EditorControl
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        public SceneEditor(ContentControl root, Grid inspector, string path, string sceneName) : base(root, inspector, path)
        {
            InitializeComponent();
            Host.SceneName = sceneName;
        }

        public override void OnShow() => SceneManager.LoadCopy(Host.SceneName);
        
        public override void OnHide() {
            if (SceneManager.Current == null) return;
            SceneManager.Replace(Host.SceneName, SceneManager.Current);
            SceneManager.Unload();
        }
        
        public override void OnClose() => Host.Close();

        private void ChangeMode(object sender, RoutedEventArgs e)
        {
            if (sender is not TabControl control) return;
            if (SceneManager.Current == null || !Host.IsLoaded) return;
            SceneTree.ItemsSource = control.SelectedIndex switch
            {
                0 => BuildCollectionTree(SceneManager.Current),
                1 => BuildTransformTree(SceneManager.Current),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private IEnumerable<TreeViewItem> BuildTransformTree(Collection collection)
        {
            List<TreeViewItem> items = [];

            return items;
        }

        private IEnumerable<TreeViewItem> BuildCollectionTree(Collection collection)
        {
            List<TreeViewItem> items = [];
            
            foreach (var (key, value) in collection.Collections)
            {
                var item = new TreeViewItem
                {
                    Header = key,
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Collections24 },
                    ItemsSource = BuildCollectionTree(value)
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
                    UpdateInspector(key, value);
                };
                items.Add(item);
            }
            foreach (var entity in collection.Entities)
            {
                var item = new TreeViewItem
                {
                    Header = entity.Name,
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Circle24 },
                    ItemsSource = BuildEntityTree(entity)
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
                    UpdateInspector(entity.Name, entity);
                };
                items.Add(item);
            }
            foreach (var system in collection.Systems)
            {
                var item = new TreeViewItem
                {
                    Header = system.GetType().Name,
                    Icon = new SymbolIcon { Symbol = SymbolRegular.System24 }
                };
                item.Selected += (_, _) => UpdateInspector(system.GetType().Name, system);
                items.Add(item);
            }

            return items;
        }
        private IEnumerable<TreeViewItem> BuildEntityTree(Entity entity)
        {
            List<TreeViewItem> items = [];

            foreach (var component in entity.GetComponents())
            {
                var item = new TreeViewItem
                {
                    Header = component.GetType().Name,
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Diamond24 }
                };
                item.Selected += (_, _) => UpdateInspector(component.GetType().Name, component);
                items.Add(item);
            }
            return items;
        }

        public void UpdateInspector(string title, object obj)
        {
            Inspector.Children.Clear();
            var titleBox = new TextBlock
            {
                Text = title,
                FontSize = 20,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10)
            };
            Grid.SetRow(titleBox, Inspector.RowDefinitions.Count);
            Grid.SetColumnSpan(titleBox, 2);
            Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            Inspector.Children.Add(titleBox);
            
            UpdateGroup(Inspector, obj);
        }
        private void UpdateGroup(Grid grid, object obj)
        {
            var type = obj.GetType();
            foreach (var info in type.GetFields(Flags))
            {
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute != null) AddFieldInInspector(grid, inspectorAttribute, info, 
                    () => info.GetValue(obj), value => info.SetValue(obj, value), info.FieldType);
            }
            foreach (var info in type.GetProperties(Flags))
            {
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute != null) AddFieldInInspector(grid, inspectorAttribute, info, 
                    () => info.GetValue(obj), value => info.SetValue(obj, value), info.PropertyType);
            }
        }

        private void AddFieldInInspector(Grid grid, ShowInInspectorAttribute attribute, MemberInfo info,
            Func<object?> getValue, Action<object?> setValue, Type dataType)
        {
            var name = info.Name.SplitCamelCase();
            if (typeof(Enum).IsAssignableFrom(dataType))
            {
                var box = new ComboBox
                {
                    SelectedValue = getValue(),
                    ItemsSource = Enum.GetValues(dataType),
                    IsReadOnly = true,
                    Margin = new Thickness(10),
                    IsEnabled = attribute.Editable
                };
                box.SelectionChanged += (_, _) => setValue(box.SelectedValue);
                CreateField(grid, name, box);
            }
            else if (dataType == typeof(bool))
            {
                var box = new CheckBox
                {
                    IsChecked = getValue() is true,
                    IsEnabled = attribute.Editable
                };
                box.Checked += (_, _) => setValue(true);
                box.Unchecked += (_, _) => setValue(false);
                CreateField(grid, name, box);
            }
            else if (typeof(IConvertible).IsAssignableFrom(dataType))
            {
                var box = new TextBox
                {
                    Text = Convert.ToString(getValue()) ?? "",
                };
                box.SelectionChanged += (_, _) =>
                {
                    try
                    {
                        setValue(Convert.ChangeType(box.Text, dataType));
                    }
                    catch
                    {
                    }
                };
                CreateField(grid, name, box);
            }
            else if (dataType == typeof(sbyte)
                     || dataType == typeof(ushort)
                     || dataType == typeof(uint)
                     || dataType == typeof(ulong)
                     || dataType == typeof(byte)
                     || dataType == typeof(short)
                     || dataType == typeof(int)
                     || dataType == typeof(long)
                     || dataType == typeof(Half)
                     || dataType == typeof(float)
                     || dataType == typeof(double)
                     || dataType == typeof(decimal))
            {
                var box = new NumberBox
                {
                    Value = Convert.ToDouble(getValue()),
                    Margin = new Thickness(10),
                    IsEnabled = attribute.Editable
                };
                box.ValueChanged += (_, _) => setValue(Convert.ChangeType(box.Value, dataType));
                CreateField(grid, name, box);
            }
            else
            {
                var value = getValue();
                var group = CreateGroup(grid, attribute, name, group =>
                {
                    if (value != null) return;
                    var button = new Button
                    {
                        Content = "Create",
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        HorizontalContentAlignment = HorizontalAlignment.Center
                    };
                    Grid.SetColumnSpan(button, 2);
                    button.Click += (_, _) =>
                    {
                        group.Children.Clear();
                        value = dataType.CreateInstance(true);
                        setValue(value);
                        UpdateGroup(group, value);
                    };
                    group.Children.Add(button);
                });
                if (value != null) UpdateGroup(group, value);
            }
        }

        private void CreateField(Grid root, string name, UIElement content)
        {
            var label = new TextBlock
            {
                Text = name,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10)
            };
            Grid.SetRow(label, root.RowDefinitions.Count);
            root.Children.Add(label);

            Grid.SetRow(content, root.RowDefinitions.Count);
            Grid.SetColumn(content, 1);
            root.Children.Add(content);
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        }

        private Grid CreateGroup(Grid root, ShowInInspectorAttribute attribute, string name, Action<Grid>? expanded = null, Action<Grid>? collapsed = null)
        {
            var content = new Grid();
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            var expander = new Expander
            {
                Header = name,
                Content = content,
                IsExpanded = !attribute.Editable,
                IsEnabled = attribute.Editable
            };
            expander.Expanded += (_, _) => expanded?.Invoke(content);
            expander.Collapsed += (_, _) => collapsed?.Invoke(content);
            var index = root.RowDefinitions.Count;
            Grid.SetRow(expander, index);
            Grid.SetColumnSpan(expander, 2);
            root.Children.Add(expander);
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            return content;
        }
    }
    public static class Utils
    {
        public static bool IsSelectedRecursively(this TreeViewItem item)
        {
            return item.ItemsSource != null && item.ItemsSource.OfType<TreeViewItem>()
                .Any(i => i.IsSelected || i.IsSelectedRecursively());
        }
    }


    public class Mode
    {
        public string Title { get; set; }
        public SymbolRegular Symbol { get; set; }
    }
}
