using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using IgdrasilAssetBundleEditor.Helpers;
using IgdrasilAssetBundleEditor.Helpers.ContextMenus;
using IgdrasilAssetBundleEditor.Helpers.DragDropTools;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.Localization;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Building;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using MemberType = IgdrasilEngine.Engine.Utils.MemberType;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TextBox = Wpf.Ui.Controls.TextBox;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;
using VerticalAlignment = System.Windows.VerticalAlignment;

namespace IgdrasilAssetBundleEditor.ViewModels.Pages
{
    public partial class EditorViewModel : ObservableObject
    {
        public static readonly List<Assembly> Assemblies = [
            Assembly.LoadFrom("IgdrasilEngine.dll")
        ];
        
        private AssetBundle? _bundle;
        private Guid _guid;
        private object? _content;
        
        [ObservableProperty]
        private List<TreeViewItem> _tree = [];
        [ObservableProperty]
        private ContextMenu? _menu;

        public Grid Inspector;
        private void Update()
        {
            if (_content == null) return;
            Inspector.Children.Clear();
            Inspector.RowDefinitions.Clear();
            
            switch (_content)
            {
                case Scene scene:
                {
                    Tree = BuildCollectionTree(scene);
                    
                    Menu = ContextMenuFactory.Create(scene,
                        (mode, _) =>
                        {
                            if (mode is "update") Update();
                        },
                        mode => mode is "update");
                    break;
                }
                case ILocalizationTable table:
                {
                    var add = new MenuItem {
                        Header = "Add",
                        Icon = new SymbolIcon{ Symbol = SymbolRegular.Add24 }
                    };
                    add.Click += (_, _) => {
                        var dialog = new StringDialog("Localization Tag");
                        if (dialog.ShowDialog() is not true) return;
                        var type = typeof(LocalizedAsset<>).MakeGenericType(
                            table.GetType().GenericTypeArguments[0]);
                        table[dialog.SelectedValue] = (ILocalizedAsset) type.CreateInstance(true);
                        Update();
                    };
                    Menu = new ContextMenu { Items = { add } };
                    Tree = table.Select(pair =>
                    {
                        var item = new TreeViewItem
                        {
                            Header = $"{pair.Key}",
                            IsExpanded = true,
                            ContextMenu = ContextMenuFactory.Create(pair.Value, (tag, _) =>
                            {
                                switch (tag)
                                {
                                    case "update":
                                        Update();
                                        break;
                                    case "remove":
                                        table.Remove(pair.Key);
                                        Update();
                                        break;
                                }
                            }, tag => tag is "update" or "remove")
                        };  
                        item.Selected += (_, _) => UpdateLocalizationTableInspector(pair.Key, pair.Value);
                        return item;
                    }).ToList();
                    break;
                }
                case AssetBundle bundle:
                {
                    var add = new MenuItem {
                        Header = "Add",
                        Icon = new SymbolIcon{ Symbol = SymbolRegular.Add24 }
                    };
                    add.Click += (_, _) => {
                        var types = Assemblies
                            .SelectMany(assembly => assembly.GetTypes())
                            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericType: false})
                            .ToDictionary(type => {
                                var displayName = type.Name;
                                // if (type.Namespace != null)
                                //     displayName = $"{type.Namespace[(type.Namespace.LastIndexOf('.') + 1)..]}.{displayName}";
                                return $"{type.Assembly.GetName().Name} - {displayName}";
                            }, type => type);
                        
                        var dialog = new ComboDialog("Block Type", types.Keys);
                        if (dialog.ShowDialog() is not true) return;
                        var type = types[(string)dialog.SelectedValue];
                        string key;
                        if (bundle.Types.ContainsValue(type)) key = bundle.Types.First(pair => pair.Value == type).Key;
                        else
                        {
                            key = type.Name;
                            var count = 0;
                            while (bundle.Types.ContainsKey(key)) key = $"{type.Name}_{++count}";
                            bundle.Types.Add(key, type);
                        }
                        bundle.Add(new BundleDataBlock(Guid.NewGuid(), key));
                        Update();
                    };
                    Menu = new ContextMenu { Items = { add } };
                    Tree = bundle.Select(block =>
                    {
                        var item = new TreeViewItem
                        {
                            Header = $"{block.GUID} - {block.Type}",
                            IsExpanded = true,
                            ContextMenu = ContextMenuFactory.Create(block, (tag, _) =>
                            {
                                switch (tag)
                                {
                                    case "update":
                                        Update();
                                        break;
                                    case "remove":
                                        bundle.Remove(block.GUID);
                                        Update();
                                        break;
                                }
                            }, tag => tag is "update" or "remove"),
                            ItemsSource = block.References.Select(pair => ReferenceToTreeViewItem(pair,
                                () => block.References.Remove(pair.Key),
                                reference => block.References[pair.Key] = reference, name =>
                                {
                                    block.References[name] = block.References[pair.Key];
                                    block.References.Remove(pair.Key);
                                }))
                        };
                        item.MouseDoubleClick += (_, _) =>
                            DragDropHelper.Invoke(item, block.GUID, DragDropEffects.Move, guid =>
                            {
                                if (guid == Guid.Empty) Update();
                            });
                        
                        return item;
                    }).ToList();
                    break;
                }
            }
        }

        private void UpdateLocalizationTableInspector(string tag, ILocalizedAsset asset)
        {
            Inspector.Children.Clear();
            Inspector.RowDefinitions.Clear();
            var titleBox = new TextBlock
            {
                Text = tag,
                FontSize = 20,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10)
            };
            
            Grid.SetRow(titleBox, Inspector.RowDefinitions.Count);
            Grid.SetColumnSpan(titleBox, 2);
            Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            Inspector.Children.Add(titleBox);
            foreach (var obj in asset)
            {
                if (obj == null) continue;
                var type = obj.GetType();
                var lang = (string)type.GetProperty("Key", MemberType.AllInstance)?.GetValue(obj)!;
                var value = type.GetProperty("Value", MemberType.AllInstance)?.GetValue(obj);
                AddFieldInInspector(Inspector, true,
                    content =>
                    {
                        var menu = ContextMenuFactory.Create(null, (tag, _) =>
                        {
                            switch (tag)
                            {
                                case "remove":
                                    asset.Remove(lang);
                                    Update();
                                    break;
                            }
                        }, tag => tag is "update" or "remove");
                        var dict = CultureInfo.GetCultures(CultureTypes.AllCultures)
                            .ToDictionary(culture => culture.DisplayName, culture => culture.ThreeLetterISOLanguageName);
                        var label = new ComboBox
                        {
                            SelectedValue = dict.First(kvp => kvp.Value == lang).Key,
                            Margin = new Thickness(10),
                            ItemsSource = dict.Keys,
                            IsEditable = true,
                            IsTextSearchEnabled = true,
                            IsTextSearchCaseSensitive = false
                        };
                        label.SelectionChanged += (_, _) => { 
                            try {
                                var language = dict[(string)label.SelectedValue];
                                asset[language] = asset[lang];
                                asset.Remove(lang);
                                lang = language;
                            } catch {} 
                        };
                        label.ContextMenu = menu;
                        Grid.SetRow(label, Inspector.RowDefinitions.Count);
                        Inspector.Children.Add(label);

                        content.ContextMenu = menu;
                        Grid.SetRow(content, Inspector.RowDefinitions.Count);
                        Grid.SetColumn(content, 1);
                        Inspector.Children.Add(content);
                        Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
                    },
                    lang, asset.Type, () => value, val =>
                    {
                        if (val != null) asset[lang] = val;
                        else MessageBox.Show("Null value!", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }, null);
            }
            
            var add = new Button
            {
                Content = "Add",
                FontSize = 20,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = new Thickness(10)
            };
            add.Click += (_, _) =>
            {
                asset[CultureInfo.InvariantCulture] = asset.Type.GetDefaultValue();
                UpdateLocalizationTableInspector(tag, asset);
            };
            
            Grid.SetRow(add, Inspector.RowDefinitions.Count);
            Grid.SetColumnSpan(add, 2);
            Inspector.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            Inspector.Children.Add(add);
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
                                    Update();
                                    break;
                                case "remove":
                                    collection.Collections.Remove(pair.Key);
                                    Update();
                                    break;
                                case "rename":
                                    if (!collection.Collections.TryAdd((string) value, pair.Value)) return;
                                    collection.Collections.Remove(pair.Key);
                                    Update();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove" or "rename"),
                    
                    Header = pair.Key
                };
                item.Selected += (_, _) =>
                {
                    if (item.IsSelectedRecursively()) return;
                    UpdateSceneInspector(pair.Key, pair.Value, () => item.Header = pair.Key);
                };

                item.Drop += (_, e) =>
                {
                    DragDropHelper.TestDrag<CollectionData>(e, data =>
                    {
                        if (data == null) return null;
                        if (data.Collection.GUID == collection.GUID) return data;
                        return collection.Collections.TryAdd(data.Name, data.Collection) ? null : data;
                    });
                    DragDropHelper.TestDrag<Entity>(e, entity =>
                    {
                        if (entity != null) collection.Entities.Add(entity);
                        return null;
                    });
                    DragDropHelper.TestDrag<IgdrasilEngine.Engine.ECS.System>(e, system =>
                    {
                        if (system != null) collection.Systems.Add(system);
                        return null;
                    });
                };

                item.MouseDoubleClick += (_, _) =>
                {
                    DragDropHelper.Invoke(item, new CollectionData(pair.Key, pair.Value), DragDropEffects.Move, data =>
                    {
                        if (data != null) return;
                        collection.Collections.Remove(pair.Key);
                        Update();
                    });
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
                                    Update();
                                    break;
                                case "remove":
                                    collection.Entities.Remove(entity);
                                    Update();
                                    break;
                                case "rename":
                                    entity.Name = (string) value;
                                    Update();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove" or "rename")
                };
                item.Selected += (_, _) => {
                    if (item.IsSelectedRecursively()) return;
                    UpdateSceneInspector(entity.Name, entity, () => {
                        item.Header = entity.Name;
                        item.Opacity = entity.IsActive ? 1 : 0.5;
                    });
                };
                item.Drop += (_, e) =>
                    DragDropHelper.TestDrag<Component>(e, component =>
                    {
                        if (component != null) entity.AddComponent(component);
                        return null;
                    });
                
                item.MouseDoubleClick += (_, _) => {
                    DragDropHelper.Invoke(item, entity, DragDropEffects.Move, data =>
                    {  
                        if (data != null) return;
                        collection.Entities.Remove(entity);
                        Update();
                    });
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
                                    Update();
                                    break;
                                case "remove":
                                    collection.Systems.Remove(system);
                                    Update();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove")
                };
                item.Selected += (_, _) => UpdateSceneInspector(system.GetType().Name, system, () => {
                        item.Header = system.GetType().Name;
                        item.Opacity = system.IsActive ? 1 : 0.5;
                    });
                item.MouseDoubleClick += (_, _) => {
                    DragDropHelper.Invoke(item, system, DragDropEffects.Move, data =>
                    {  
                        if (data != null) return;
                        collection.Systems.Remove(system);
                        Update();
                    });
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
                                    Update();
                                    break;
                                case "remove":
                                    entity.RemoveComponent(component);
                                    Update();
                                    break;
                            }
                        },
                        mode => mode is "update" or "remove")
                };
                item.Selected += (_, _) => UpdateSceneInspector(component.GetType().Name, component, () => item.Header = component.GetType().Name);
                item.MouseDoubleClick += (_, _) => {
                    
                    DragDropHelper.Invoke(item, component, DragDropEffects.Move, data =>
                    {  
                        if (data != null) return;
                        entity.RemoveComponent(component);
                        Update();
                    });
                };
                items.Add(item);
            }
            return items;
        }
        private void UpdateSceneInspector(string title, object obj, Action? updateObject)
        {
            Inspector.Children.Clear();
            Inspector.RowDefinitions.Clear();
            var titleBox = new TextBlock
            {
                Text = title,
                FontSize = 20,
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
        private void AddFieldInInspector(Grid grid, bool editable, Action<FrameworkElement> createContent, string name, Type dataType, 
            Func<object?> getValue, Action<object?> setValue, Action? updateObject) {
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
                    IsEnabled = editable,
                    Margin = new Thickness(10)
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
                    Margin = new Thickness(10)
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
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(10)
                    };
                    Grid.SetColumnSpan(create, 2);
                    create.Click += (_, _) =>
                    {
                        value = (IEnumerable) dataType.CreateInstance(true);
                        setValue(value);
                        UpdateListGroup(group, editable, value, updateObject, setValue);
                        Update();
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
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(10)
                    };
                    Grid.SetColumnSpan(create, 2);
                    create.Click += (_, _) =>
                    {
                        if (dataType == typeof(object) || dataType.IsAbstract || dataType.IsInterface || dataType.IsGenericType)
                        {
                            var type1 = dataType;
                            var types = ProjectManager.Assemblies.SelectMany(assembly => assembly.GetTypes())
                                .Where(type => type1.IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false, IsGenericType: false })
                                .ToDictionary(type => {
                                    var displayName = type.Name;
                                    // if (type.Namespace != null)
                                    //     displayName = $"{type.Namespace[(type.Namespace.LastIndexOf('.') + 1)..]}.{displayName}";
                                    return $"{type.Assembly.GetName().Name} - {displayName}";
                                }, type => type);
                            
                            var typeDialog = new ComboDialog("Value type selection!", types.Keys);
                            if (typeDialog.ShowDialog() is not true) return;
                            dataType = types[(string)typeDialog.SelectedValue];
                        }
                        value = dataType.CreateInstance(true);
                        setValue(value);
                        UpdateGroup(group, editable, value, updateObject);
                        Update();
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

        private class CollectionData(string name, Collection collection)
        {
            public string Name { get; } = name;
            public Collection Collection { get; } = collection;
        }

        private TreeViewItem ReferenceToTreeViewItem(KeyValuePair<string, IReference> pair, 
            Action remove, 
            Action<IReference> changeType, 
            Action<string>? changeName) {
            switch (pair.Value)
            {
                case ArrayReference array: {
                    return new TreeViewItem {
                        Header = $"{pair.Key}: {pair.Value}",
                        IsExpanded = true,
                        ContextMenu = ContextMenuFactory.Create(array, (tag, content) =>
                            {
                                switch (tag)
                                {
                                    case "change_type":
                                        changeType((IReference)content);
                                        Update();
                                        break;
                                    case "rename":
                                        changeName((string)content);
                                        Update();
                                        break;
                                    case "remove":
                                        remove();
                                        Update();
                                        break;
                                    case "update":
                                        Update();
                                        break;
                                }
                            },
                            tag => tag is "remove" or "change_type" or "update" ||
                                   (changeName != null && tag is "rename")),
                        ItemsSource = array.References.Select((reference, i) => ReferenceToTreeViewItem(
                            new KeyValuePair<string, IReference>(i.ToString(), reference), () =>
                            {
                                array.References.RemoveAt(i);
                                Update();
                            }, (reference) =>
                            {
                                array.References[i] = reference;
                                Update();
                            }, null))
                    };
                }
                case LinkReference link: {
                    var item = new TreeViewItem {
                        Header = $"{pair.Key}: {link.GUID.ToString()}",
                        IsExpanded = true,
                        ContextMenu = ContextMenuFactory.Create(link, (tag, content) =>
                        {
                            switch (tag)
                            {
                                case "change_type":
                                    changeType((IReference)content);
                                    Update();
                                    break;
                                case "rename":
                                    changeName((string)content);
                                    Update();
                                    break;
                                case "remove":
                                    remove();
                                    Update();
                                    break;
                            }
                        }, tag => tag is "remove" or "change_type" || (changeName != null && tag is "rename")),
                    };
                    item.MouseDoubleClick += (_, _) =>
                        DragDropHelper.Invoke(item, link.GUID, DragDropEffects.Move, guid =>
                        {
                            if (guid == Guid.Empty) Update();
                        });
                    item.Drop += (_, e) =>
                        DragDropHelper.TestDrag<Guid>(e, guid =>
                        {
                            if (guid == Guid.Empty) return Guid.Empty;
                            link.GUID = guid;
                            return Guid.Empty;
                        });
                    return item;
                }
                case NullReference @null: {
                    return new TreeViewItem {
                        Header = $"{pair.Key}: null",
                        IsExpanded = true,
                        ContextMenu = ContextMenuFactory.Create(@null, (tag, content) =>
                        {
                            switch (tag)
                            {
                                case "change_type":
                                    changeType((IReference)content);
                                    Update();
                                    break;
                                case "rename":
                                    changeName((string)content);
                                    Update();
                                    break;
                                case "remove":
                                    remove();
                                    Update();
                                    break;
                            }
                        }, tag => tag is "remove" or "change_type" || (changeName != null && tag is "rename")),
                    };
                }
                case RealNumberReference realNumber: {
                    var template = TemplateGenerator.CreateControlTemplate(typeof(TreeViewItem), () =>
                    {
                        var grid = new Grid();
                        grid.ColumnDefinitions.Clear();
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                        grid.Children.Add(new TextBlock { Text = $"{pair.Key}: ", FontSize = 14, VerticalAlignment = VerticalAlignment.Center });
                        var data = new NumberBox { Value = realNumber.Value };
                        data.ValueChanged += (_, _) => {
                            if (data.Value.HasValue) 
                                realNumber.Value = data.Value.Value;
                        };
                        grid.Children.Add(data);
                        Grid.SetColumn(data, 1);

                        return grid;
                    });
                    return new TreeViewItem {
                        IsExpanded = true,
                        Template = template,
                        ContextMenu = ContextMenuFactory.Create(realNumber, (tag, content) =>
                        {
                            switch (tag)
                            {
                                case "change_type":
                                    changeType((IReference)content);
                                    Update();
                                    break;
                                case "rename":
                                    changeName((string)content);
                                    Update();
                                    break;
                                case "remove":
                                    remove();
                                    Update();
                                    break;
                            }
                        }, tag => tag is "remove" or "change_type" || (changeName != null && tag is "rename")),
                    };
                }
                case SignedNumberReference signedNumber: {
                    var template = TemplateGenerator.CreateControlTemplate(typeof(TreeViewItem), () =>
                    {
                        var grid = new Grid();
                        grid.ColumnDefinitions.Clear();
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                        grid.Children.Add(new TextBlock { Text = $"{pair.Key}: ", FontSize = 14, VerticalAlignment = VerticalAlignment.Center });
                        var data = new NumberBox { Value = signedNumber.Value };
                        data.ValueChanged += (_, _) =>
                        {
                            if (data.Value.HasValue)
                                signedNumber.Value = (long)data.Value.Value;
                        };
                        grid.Children.Add(data);
                        Grid.SetColumn(data, 1);

                        return grid;
                    });
                    return new TreeViewItem
                    {
                        IsExpanded = true,
                        Template = template,
                        ContextMenu = ContextMenuFactory.Create(signedNumber, (tag, content) =>
                        {
                            switch (tag)
                            {
                                case "change_type":
                                    changeType((IReference)content);
                                    Update();
                                    break;
                                case "rename":
                                    changeName((string)content);
                                    Update();
                                    break;
                                case "remove":
                                    remove();
                                    Update();
                                    break;
                            }
                        }, tag => tag is "remove" or "change_type" || (changeName != null && tag is "rename")),
                    };
                }
                case UnsignedNumberReference unsignedNumber: {
                    var template = TemplateGenerator.CreateControlTemplate(typeof(TreeViewItem), () =>
                    {
                        var grid = new Grid();
                        grid.ColumnDefinitions.Clear();
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                        grid.Children.Add(new TextBlock { Text = $"{pair.Key}: ", FontSize = 14, VerticalAlignment = VerticalAlignment.Center });
                        var data = new NumberBox { Value = unsignedNumber.Value };
                        data.ValueChanged += (_, _) =>
                        {
                            if (data.Value.HasValue)
                                unsignedNumber.Value = (ulong)data.Value.Value;
                        };
                        grid.Children.Add(data);
                        Grid.SetColumn(data, 1);

                        return grid;
                    });
                    return new TreeViewItem
                    {
                        IsExpanded = true,
                        Template = template,
                        ContextMenu = ContextMenuFactory.Create(unsignedNumber, (tag, content) =>
                        {
                            switch (tag)
                            {
                                case "change_type":
                                    changeType((IReference)content);
                                    Update();
                                    break;
                                case "rename":
                                    changeName((string)content);
                                    Update();
                                    break;
                                case "remove":
                                    remove();
                                    Update();
                                    break;
                            }
                        }, tag => tag is "remove" or "change_type" || (changeName != null && tag is "rename")),
                    };
                }
                case StringReference @string:
                {
                    var template = TemplateGenerator.CreateControlTemplate(typeof(TreeViewItem), () =>
                    {
                        var grid = new Grid();
                        grid.ColumnDefinitions.Clear();
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
                        grid.ColumnDefinitions.Add(
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                        grid.Children.Add(new TextBlock { Text = $"{pair.Key}: ", FontSize = 14, VerticalAlignment = VerticalAlignment.Center });
                        var data = new TextBox { Text = @string.Value };
                        data.TextChanged += (_, _) => @string.Value = data.Text;
                        grid.Children.Add(data);
                        Grid.SetColumn(data, 1);

                        return grid;
                    });
                    return new TreeViewItem
                    {
                        IsExpanded = true,
                        Template = template,
                        ContextMenu = ContextMenuFactory.Create(@string, (tag, content) =>
                        {
                            switch (tag)
                            {
                                case "change_type":
                                    changeType((IReference)content);
                                    Update();
                                    break;
                                case "rename":
                                    changeName((string)content);
                                    Update();
                                    break;
                                case "remove":
                                    remove();
                                    Update();
                                    break;
                            }
                        }, tag => tag is "remove" or "change_type" || (changeName != null && tag is "rename")),
                    };
                }
                default:
                    throw new NotSupportedException("Reference type is not supported");
            }
        }

        private static bool Filter(Type type) =>
            typeof(Scene).IsAssignableFrom(type) 
            || typeof(ILocalizationTable).IsAssignableFrom(type);
        
        
        public void Load(AssetBundle bundle)
        {
            _bundle = bundle;
            var dict = bundle
                .Where(block => Filter(bundle.Types[block.Type]))
                .ToDictionary(block => $"{block.Type} - {block.GUID}", block => block.GUID);
            dict["AssetBundle"] = Guid.Empty;

            if (dict.Count > 1)
            {
                var dialog = new ComboDialog("Open As", dict.Keys);
                if (dialog.ShowDialog() is not true) return;
                _guid = dict[(string)dialog.SelectedValue];
            }
            else _guid = Guid.Empty;
            _content = _guid == Guid.Empty ? _bundle : _bundle.Deserialize(_guid);
            Update();
        }
        public AssetBundle? Save()
        {
            if (_content == null || _bundle == null) return null;
            if (_guid == Guid.Empty) return _bundle;
            
            _bundle.Serialize(_guid, _content);
            return _bundle;   
        }
        public void Close()
        {
            Inspector.Children.Clear();
            Tree = null;
            Menu = null;
            
            
            _bundle = null;
            _content = null;
        }
    }
}
