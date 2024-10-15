using System.Windows.Controls;
using IgdrasilEditorLite.Models;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using Wpf.Ui.Controls;
using TreeViewItem = Wpf.Ui.Controls.TreeViewItem;

namespace IgdrasilEditorLite.Views.Elements
{
    public partial class SceneEditor : EditorControl
    {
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
                item.Selected += (_, _) => UpdateInspector(value);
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
                item.Selected += (_, _) => UpdateInspector(entity);
                items.Add(item);
            }
            foreach (var system in collection.Systems)
            {
                var item = new TreeViewItem
                {
                    Header = system.GetType().Name,
                    Icon = new SymbolIcon { Symbol = SymbolRegular.System24 }
                };
                item.Selected += (_, _) => UpdateInspector(system);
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
                item.Selected += (_, _) => UpdateInspector(component);
                items.Add(item);
            }
            return items;
        }

        public void UpdateInspector(GameObject obj)
        {
            
        }
    }

    public class Mode
    {
        public string Title { get; set; }
        public SymbolRegular Symbol { get; set; }
    }
}
