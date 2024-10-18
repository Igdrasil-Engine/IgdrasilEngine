using System.Reflection;
using System.Windows.Controls;
using System.Windows.Media;
using IgdrasilEditorLite.Models;
using IgdrasilEditorLite.Tools.Utils;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using Component = IgdrasilEngine.Engine.ECS.Component;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TextBox = Wpf.Ui.Controls.TextBox;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;
using Transform = IgdrasilEngine.Engine.Physics.Components.Transform;

namespace IgdrasilEditorLite.Views.Elements
{
    public partial class SceneEditor : EditorControl
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        
        public SceneEditor(ContentControl root, Grid inspector, string path, string sceneName) : base(root, inspector, path)
        {
            InitializeComponent();
            Host.SceneName = sceneName;
            SceneTree.AllowDrop = true;
            SceneTree.Drop += (_, e) =>
            {
                switch (ModeSelector.SelectedIndex)
                {
                    case 0:
                        DropToCollection(e, SceneManager.Current);
                        break;
                    case 1:
                        if (e.Data.GetData(typeof(GameObjectDragContent)) is not GameObjectDragContent content) return;
                        if (content.Data is not Transform t) return;
                        t.Parent = null;
                        content.Data = null;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            };
        }

        public override void OnShow() => SceneManager.LoadCopy(Host.SceneName);
        
        public override void OnHide() {
            if (SceneManager.Current == null) return;
            SceneManager.Replace(Host.SceneName, SceneManager.Current);
            SceneManager.Unload();
        }
        
        public override void OnClose() => Host.Close();

        private void ChangeMode(object sender, RoutedEventArgs e) => UpdateTree();
        

        private void UpdateTree()
        {
            if (SceneManager.Current == null || !Host.IsLoaded) return;
            SceneTree.ItemsSource = ModeSelector.SelectedIndex switch
            {
                0 => BuildCollectionTree(SceneManager.Current),
                1 => BuildTransformTree(SceneManager.Current),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private List<TreeViewItem> BuildTransformTree(Scene scene)
        {
            HashSet<Transform> transforms = [];
            foreach (var transform in GetTransforms(scene))
            {
                var t = transform;
                while (t.Parent != null) t = t.Parent;
                transforms.Add(t);
            }
            return transforms.Select(GenerateTransformNode).ToList();
        }

        private List<TreeViewItem> BuildTransformTree(Transform transform)
        {
            List<TreeViewItem> items = [];

            for (var i = 0; i < transform.GetChildCount(); i++)
                items.Add(GenerateTransformNode(transform.GetChild(i)));
            
            return items;
        }
        private TreeViewItem GenerateTransformNode(Transform transform)
        {
            var item = new TreeViewItem
            {
                Icon = new SymbolIcon { Symbol = SymbolRegular.Diamond24 },
                ItemsSource = BuildTransformTree(transform),
                AllowDrop = true,
                IsExpanded = true,
                    
                Header = transform.Entity?.Name ?? "Unnamed"
            };
            item.Selected += (_, _) =>
            {
                if (item.IsSelectedRecursively()) return;
                UpdateInspector(transform.GetType().Name, transform, () => item.Header = transform.Entity?.Name ?? "Unnamed");
            };
            item.MouseDown += (_, _) =>
            {
                Console.WriteLine("Transform drag started!");
                DragDrop.DoDragDrop(item, new GameObjectDragContent(transform), DragDropEffects.Link);
                UpdateTree();
            };
            item.Drop += (_, e) =>
            {
                if (e.Data.GetData(typeof(GameObjectDragContent)) is not GameObjectDragContent content) return;
                if (content.Data is not Transform t) return;
                if (t.GUID == transform.GUID) return;
                var check = transform;
                while (check != null)
                {
                    if (check.Parent?.GUID == t.GUID)
                    {
                        check.Parent = null;
                        break;
                    }
                    check = check.Parent;
                }
                t.Parent = transform;
                content.Data = null;
            };
            return item;
        }

        private static List<Transform> GetTransforms(Collection collection)
        {
            List<Transform> transforms = [];
            
            foreach (var child in collection.Collections.Values)
                transforms.AddRange(GetTransforms(child));

            foreach (var components in collection.Entities
                         .Select(entity => entity.GetComponents<Transform>())
                         .OfType<IEnumerable<Transform>>())
                transforms.AddRange(components);
            

            return transforms;
        }

        
        private List<TreeViewItem> BuildCollectionTree(Collection collection)
        {
            List<TreeViewItem> items = [];
            
            foreach (var pair in collection.Collections)
            {
                var item = new TreeViewItem
                {
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Collections24 },
                    ItemsSource = BuildCollectionTree(pair.Value),
                    AllowDrop = true,
                    IsExpanded = true,
                    
                    Header = pair.Key
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
                    UpdateInspector(pair.Key, pair.Value, () => item.Header = pair.Key);
                };
                item.Drop += (_, e) => DropToCollection(e, pair.Value);
                item.MouseDown += (_, _) =>
                {
                    Console.WriteLine("Collection drag started!");
                    var content = new GameObjectDragContent(pair);
                    DragDrop.DoDragDrop(item, content, DragDropEffects.Link);

                    if (content.Data != null) return;
                    collection.Collections.Remove(pair.Key);
                    UpdateTree();
                };
                items.Add(item);
            }
            foreach (var entity in collection.Entities)
            {
                var item = new TreeViewItem
                {
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Circle24 },
                    ItemsSource = BuildEntityTree(entity),
                    AllowDrop = true,
                    IsExpanded = true,
                    
                    Header = entity.Name,
                    Opacity = entity.IsActive ? 1 : 0.5
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
                    UpdateInspector(entity.Name, entity, () =>
                    {
                        item.Header = entity.Name;
                        item.Opacity = entity.IsActive ? 1 : 0.5;
                    });
                };
                item.Drop += (_, e) =>
                {
                    if (e.Data.GetData(typeof(GameObjectDragContent)) is not GameObjectDragContent content) return;
                    if (content.Data is not Component component) return;
                    entity.AddComponent(component);
                    content.Data = null;
                };
                item.MouseDown += (_, _) =>
                {
                    Console.WriteLine("Entity drag started!");
                    var content = new GameObjectDragContent(entity);
                    DragDrop.DoDragDrop(item, content, DragDropEffects.Link);

                    if (content.Data != null) return;
                    collection.Entities.Remove(entity);
                    UpdateTree();
                };
                items.Add(item);
            }
            foreach (var system in collection.Systems)
            {
                var item = new TreeViewItem
                {
                    Icon = new SymbolIcon { Symbol = SymbolRegular.System24 },
                    
                    Header = system.GetType().Name,
                    Opacity = system.IsActive ? 1 : 0.5
                };
                item.Selected += (_, _) => UpdateInspector(system.GetType().Name, system,
                    () =>
                    {
                        item.Header = system.GetType().Name;
                        item.Opacity = system.IsActive ? 1 : 0.5;
                    });
                item.MouseDown += (_, _) =>
                {
                    Console.WriteLine("System drag started!");
                    var content = new GameObjectDragContent(system);
                    DragDrop.DoDragDrop(item, content, DragDropEffects.Link);

                    if (content.Data != null) return;
                    collection.Systems.Remove(system);
                    UpdateTree();
                };
                items.Add(item);
            }

            return items;
        }
        private List<TreeViewItem> BuildEntityTree(Entity entity)
        {
            List<TreeViewItem> items = [];

            foreach (var component in entity.GetComponents())
            {
                var item = new TreeViewItem
                {
                    Header = component.GetType().Name,
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Diamond24 }
                };
                item.Selected += (_, _) => UpdateInspector(component.GetType().Name, component, 
                    () => item.Header = component.GetType().Name);
                item.MouseDown += (_, _) =>
                {
                    Console.WriteLine("Component drag started!");
                    var content = new GameObjectDragContent(component);
                    DragDrop.DoDragDrop(item, content, DragDropEffects.Link);
                    
                    if (content.Data != null) return;
                    entity.RemoveComponent(component);
                    UpdateTree();
                };
                items.Add(item);
            }
            return items;
        }
        private static void DropToCollection(DragEventArgs e, Collection collection)
        {
            Console.WriteLine("Drop to collection!");
            if (e.Data.GetData(typeof(GameObjectDragContent)) is not GameObjectDragContent content) return;
            switch (content.Data)
            {
                case KeyValuePair<string, Collection> pair:
                    if (pair.Value.GUID == collection.GUID) return;
                    if (collection.Collections.TryAdd(pair.Key, pair.Value))
                        content.Data = null;
                    break;
                case Entity entity:
                    collection.Entities.Add(entity);
                    content.Data = null;
                    break;
                case IgdrasilEngine.Engine.ECS.System system:
                    collection.Systems.Add(system);
                    content.Data = null;
                    break;
            }
        }


        private void UpdateInspector(string title, object obj, Action? update)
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
            
            UpdateGroup(Inspector, obj, update);
        }
        private void UpdateGroup(Grid grid, object obj, Action? update)
        {
            var type = obj.GetType();
            foreach (var info in type.GetFields(Flags))
            {
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute != null) AddFieldInInspector(grid, inspectorAttribute, info, 
                    () => info.GetValue(obj), value =>
                    {
                        info.SetValue(obj, value);
                        update?.Invoke();
                    }, info.FieldType, update);
            }
            foreach (var info in type.GetProperties(Flags))
            {
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute != null) AddFieldInInspector(grid, inspectorAttribute, info, 
                    () => info.GetValue(obj), value =>
                    {
                        info.SetValue(obj, value);
                        update?.Invoke();
                    }, info.PropertyType, update);
            }
        }
        private void AddFieldInInspector(Grid grid, ShowInInspectorAttribute attribute, MemberInfo info,
            Func<object?> getValue, Action<object?> setValue, Type dataType, Action? update)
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
            else
            {
                var value = getValue();
                var group = CreateGroup(grid, attribute, name, group =>
                {
                    if (value != null) return;
                    var create = new Button
                    {
                        Content = "Create",
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        HorizontalContentAlignment = HorizontalAlignment.Center
                    };
                    Grid.SetColumnSpan(create, 2);
                    create.Click += (_, _) =>
                    {
                        group.Children.Clear();
                        value = dataType.CreateInstance(true);
                        setValue(value);
                        UpdateGroup(group, value, update);
                        UpdateTree();
                    };
                    group.Children.Add(create);
                });
                if (value != null) UpdateGroup(group, value, update);
            }
        }
        private static void CreateField(Grid root, string name, UIElement content)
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
        private static Grid CreateGroup(Grid root, ShowInInspectorAttribute attribute, string name, Action<Grid>? expanded = null, Action<Grid>? collapsed = null)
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

    public class GameObjectDragContent(object? data)
    {
        public object? Data = data;
    }
}
