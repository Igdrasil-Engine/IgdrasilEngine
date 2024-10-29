using System.Collections;
using System.Reflection;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Helpers.ContextMenus;
using IgdrasilEditorLite.Views.Dialogs;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using Component = IgdrasilEngine.Engine.ECS.Component;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TextBox = Wpf.Ui.Controls.TextBox;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;
using Transform = IgdrasilEngine.Engine.Physics.Components.Transform;

namespace IgdrasilEditorLite.Views.Elements.Editor
{
    public partial class SceneEditor : EditorControl
    {
        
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
            switch (ModeSelector.SelectedIndex)
            {
                case 0:
                    SceneTree.ItemsSource = BuildCollectionTree(SceneManager.Current);
                    SceneTree.ContextMenu = ContextMenuFactory.Create(SceneManager.Current,
                        (mode, _) =>
                        {
                            if (mode is "update") UpdateTree();
                        },
                        mode => mode is "update");
                    break;
                case 1:
                    SceneTree.ItemsSource = BuildTransformTree(SceneManager.Current);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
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
                    ContextMenu = ContextMenuFactory.Create(pair.Value,
                        (mode, value) =>
                        {
                            switch (mode)
                            {
                                case "update":
                                    UpdateTree();
                                    break;
                                case "remove":
                                    collection.Collections.Remove(pair.Key);
                                    UpdateTree();
                                    break;
                                case "rename":
                                    if (!collection.Collections.TryAdd((string) value, pair.Value)) return;
                                    collection.Collections.Remove(pair.Key);
                                    UpdateTree();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove" or "rename"),
                    
                    Header = pair.Key
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
                    UpdateInspector(pair.Key, pair.Value, () => item.Header = pair.Key);
                };
                item.Drop += (_, e) => DropToCollection(e, pair.Value);
                item.MouseDoubleClick += (_, _) =>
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
                    Opacity = entity.IsActive ? 1 : 0.5,
                    ContextMenu = ContextMenuFactory.Create(entity,
                        (mode, value) =>
                        {
                            switch (mode)
                            {
                                case "update":
                                    UpdateTree();
                                    break;
                                case "remove":
                                    collection.Entities.Remove(entity);
                                    UpdateTree();
                                    break;
                                case "rename":
                                    entity.Name = (string) value;
                                    UpdateTree();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove" or "rename")
                };
                item.Selected += (_, _) => {
                    if (item.IsSelectedRecursively()) return;
                    UpdateInspector(entity.Name, entity, () => {
                        item.Header = entity.Name;
                        item.Opacity = entity.IsActive ? 1 : 0.5;
                    });
                };
                item.Drop += (_, e) => {
                    if (e.Data.GetData(typeof(GameObjectDragContent)) is not GameObjectDragContent content) return;
                    if (content.Data is not Component component) return;
                    entity.AddComponent(component);
                    content.Data = null;
                };
                item.MouseDoubleClick += (_, _) => {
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
                    Opacity = system.IsActive ? 1 : 0.5,
                    ContextMenu = ContextMenuFactory.Create(system,
                        (mode, value) =>
                        {
                            switch (mode)
                            {
                                case "update":
                                    UpdateTree();
                                    break;
                                case "remove":
                                    collection.Systems.Remove(system);
                                    UpdateTree();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove")
                };
                item.Selected += (_, _) => UpdateInspector(system.GetType().Name, system, () => {
                        item.Header = system.GetType().Name;
                        item.Opacity = system.IsActive ? 1 : 0.5;
                    });
                item.MouseDoubleClick += (_, _) => {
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
                    Icon = new SymbolIcon { Symbol = SymbolRegular.Diamond24 },
                    ContextMenu = ContextMenuFactory.Create(component,
                        (mode, _) =>
                        {
                            switch (mode)
                            {
                                case "update":
                                    UpdateTree();
                                    break;
                                case "remove":
                                    entity.RemoveComponent(component);
                                    UpdateTree();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove")
                };
                item.Selected += (_, _) => UpdateInspector(component.GetType().Name, component, () => item.Header = component.GetType().Name);
                item.MouseDoubleClick += (_, _) => {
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


        private void UpdateInspector(string title, object obj, Action? updateObject)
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
            
            UpdateGroup(Inspector, true, obj, updateObject);
        }
        private void UpdateGroup(Grid group, bool editable, object obj, Action? updateObject)
        {
            group.Children.Clear();
            var type = obj.GetType();
            foreach (var info in type.GetFields(MemberType.AllInstance))
            {
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute == null) continue;
                var name = info.Name.SplitCamelCase();
                AddFieldInInspector(group, editable & inspectorAttribute.Editable,
                    content => CreateField(group, name, content), name, info.FieldType,
                    () => info.GetValue(obj), value =>
                    {
                        info.SetValue(obj, value);
                        updateObject?.Invoke();
                    }, updateObject);
            }

            foreach (var info in type.GetProperties(MemberType.AllInstance))
            {
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute == null) continue;
                var name = info.Name.SplitCamelCase();
                AddFieldInInspector(group, editable & inspectorAttribute.Editable, 
                    content => CreateField(group, name, content), name, info.PropertyType, 
                    () => info.GetValue(obj), value =>
                    {
                        info.SetValue(obj, value);
                        updateObject?.Invoke();
                    }, updateObject);
            }
        }
        private void UpdateListGroup(Grid grid, bool editable, IEnumerable enumerable, Action? updateObject, Action<IEnumerable?> setValue)
        {
            grid.Children.Clear();
            if (enumerable.GetType().IsArray)
            {
                var array = (Array)enumerable;
                AddButton(() =>
                {
                    var type = enumerable.GetType();
                    var elemType = type.GetElementType();
                    var resizeMethod = typeof(Array).GetMethod("Resize", MemberType.PublicStatic);
                    var properResizeMethod = resizeMethod.MakeGenericMethod(elemType);
                    var parameters = new object[] { enumerable, array.Length + 1 };
                    properResizeMethod.Invoke(null, parameters);
                    enumerable = parameters[0] as IEnumerable;
                    setValue(enumerable);
                    array = (Array)enumerable;
                    array.SetValue(default, array.Length - 1);
                    UpdateListGroup(grid, editable, enumerable, updateObject, setValue);
                });
                
                var elementType = enumerable.GetType().GetElementType()!;
                var index = 0;
                foreach (var obj in enumerable)
                {
                    var index1 = index;
                    AddFieldInInspector(grid, false,
                        content => CreateField(grid, $"{index1}", content),
                        $"{index1}", elementType ?? obj.GetType(), () => obj, 
                        val => array.SetValue(val, index1), updateObject);
                    index++;
                }
                return;
            }

            switch (enumerable)
            {
                case IList list:
                {
                    var arguments = enumerable.GetType().GenericTypeArguments;
                    
                    AddButton(() =>
                    {
                        list.Add(default);
                        UpdateListGroup(grid, editable, enumerable, updateObject, setValue);
                    });
                
                    var elementType = arguments.Length == 1 ? arguments[0] : enumerable.GetType().GetElementType();
                    var index = 0;
                    foreach (var obj in enumerable)
                    {
                        var index1 = index;
                        AddFieldInInspector(grid, false,
                            content => CreateField(grid, $"{index1}", content),
                            $"{index1}", elementType ?? obj.GetType(), () => obj, val => list[index1] = val, updateObject);
                        index++;
                    }
                    return;
                }
                case IDictionary dictionary:
                {
                    var arguments = enumerable.GetType().GenericTypeArguments;
                    if (arguments[0] == typeof(string))
                    {
                        AddButton(() => { dictionary.Add("key", default); });

                        foreach (DictionaryEntry entry in dictionary)
                        {
                            AddFieldInInspector(grid, editable,
                                content =>
                                {
                                    var key = new TextBox
                                    {
                                        Text = (string)entry.Key,
                                        Foreground = Brushes.White,
                                        VerticalAlignment = VerticalAlignment.Center,
                                        Margin = new Thickness(10)
                                    };
                                    key.TextChanged += (_, _) =>
                                    {
                                        dictionary.Remove(entry.Key);
                                        dictionary.Add(key.Text, entry.Value);
                                    };
                                    Grid.SetRow(key, grid.RowDefinitions.Count);
                                    grid.Children.Add(key);

                                    Grid.SetRow(content, grid.RowDefinitions.Count);
                                    Grid.SetColumn(content, 1);
                                    grid.Children.Add(content);
                                    grid.RowDefinitions.Add(new RowDefinition
                                        { Height = new GridLength(1, GridUnitType.Auto) });
                                },
                                arguments[1].Name,
                                arguments[1], () => entry.Value, val => dictionary[entry.Key] = val, updateObject);
                        }

                        return;
                    }

                    break;
                }
                default:
                {
                    var index = 0;
                    foreach (var obj in enumerable)
                    {
                        var index1 = index;
                        AddFieldInInspector(grid, false,
                            content => CreateField(grid, $"{index1}", content),
                            $"{index1}", obj.GetType(), () => obj, _ => { }, updateObject);
                        index++;
                    }
                    return;
                }
            }
            return;
            void AddButton(Action click)
            {
                var add = new Button
                {
                    Content = "Add",
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    HorizontalContentAlignment = HorizontalAlignment.Center
                };
                Grid.SetColumnSpan(add, 2);
                add.Click += (_, _) => click.Invoke();
                grid.Children.Add(add);
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            }
        }
        private void AddFieldInInspector(Grid grid, bool editable, Action<UIElement> createContent, string name, Type dataType, 
            Func<object?> getValue, Action<object?> setValue, Action? updateObject)
        {
            if (typeof(Enum).IsAssignableFrom(dataType))
            {
                var box = new ComboBox
                {
                    SelectedValue = getValue(),
                    ItemsSource = Enum.GetValues(dataType),
                    IsReadOnly = true,
                    Margin = new Thickness(10),
                    IsEnabled = editable
                };
                box.SelectionChanged += (_, _) => setValue(box.SelectedValue);
                createContent(box);
            }
            else if (dataType == typeof(bool))
            {
                var box = new CheckBox
                {
                    IsChecked = getValue() is true,
                    IsEnabled = editable
                };
                box.Checked += (_, _) => setValue(true);
                box.Unchecked += (_, _) => setValue(false);
                createContent(box);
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
                    IsEnabled = editable
                };
                box.ValueChanged += (_, _) => setValue(Convert.ChangeType(box.Value, dataType));
                createContent(box);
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
                createContent(box);
            }
            else if (typeof(IEnumerable).IsAssignableFrom(dataType))
            {
                var value = getValue() as IEnumerable;
                var group = CreateGroup(grid, name, group =>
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
                        value = (IEnumerable) dataType.CreateInstance(true);
                        setValue(value);
                        UpdateListGroup(group, editable, value, updateObject, setValue);
                        UpdateTree();
                    };
                    group.Children.Add(create);
                });
                if (value != null) UpdateListGroup(group, editable, value, updateObject, setValue);
            }
            else
            {
                var value = getValue();
                var group = CreateGroup(grid, name, group =>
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
                        if (dataType == typeof(object) || dataType.IsAbstract || dataType.IsInterface || dataType.IsGenericType)
                        {
                            var type1 = dataType;
                            var types = ProjectManager.Assemblies.SelectMany(assembly => assembly.GetTypes())
                                .Where(type => type1.IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false, IsGenericType: false });
                            var template = TemplateGenerator.CreateDataTemplate(() =>
                            {
                                var block = new TextBlock();
                                block.SetBinding(TextBlock.TextProperty, new Binding("Name"));
                                return block;
                            });
                            var typeDialog = new ComboDialog("Value type selection!", types, template);
                            if (typeDialog.ShowDialog() is not true) return;
                            dataType = (Type) typeDialog.SelectedValue;
                        }
                        value = dataType.CreateInstance(true);
                        setValue(value);
                        UpdateGroup(group, editable, value, updateObject);
                        UpdateTree();
                    };
                    group.Children.Add(create);
                });
                if (value != null) UpdateGroup(group, editable, value, updateObject);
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
        private static Grid CreateGroup(Grid root, string name, Action<Grid>? expanded = null, Action<Grid>? collapsed = null)
        {
            var content = new Grid();
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            var expander = new Expander
            {
                Header = name,
                Content = content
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
