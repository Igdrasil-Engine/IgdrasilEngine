using System.IO;
using System.Windows.Forms;
using IgdrasilAssetBundleEditor.Helpers;
using IgdrasilAssetBundleEditor.ViewModels.Windows;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilAuto.Editor.Tools;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.Localization;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using Wpf.Ui;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Application = System.Windows.Application;
using Binding = System.Windows.Data.Binding;
using MessageBox = System.Windows.Forms.MessageBox;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;

namespace IgdrasilAssetBundleEditor.Views.Windows
{
    public partial class MainWindow : INavigationWindow
    {
        public event Action<AssetBundle>? OnBundleLoaded;
        public event Func<AssetBundle?>? OnBundleSaved;
        public event Action? OnBundleClosed;
        
        private string? _path = null;
        private string? _type = null;
        
        public MainWindowViewModel ViewModel { get; }

        public MainWindow(
            MainWindowViewModel viewModel,
            IPageService pageService,
            INavigationService navigationService
        )
        {
            ViewModel = viewModel;
            DataContext = this;

            SystemThemeWatcher.Watch(this);

            InitializeComponent();
            SetPageService(pageService);

            navigationService.SetNavigationControl(RootNavigation);
        }

        #region INavigationWindow methods

        public INavigationView GetNavigation() => RootNavigation;

        public bool Navigate(Type pageType) => RootNavigation.Navigate(pageType);

        public void SetPageService(IPageService pageService) => RootNavigation.SetPageService(pageService);

        public void ShowWindow() => Show();

        public void CloseWindow() => Close();

        #endregion INavigationWindow methods

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

           Application.Current.Shutdown();
        }

        INavigationView INavigationWindow.GetNavigation()
        {
            return RootNavigation;
        }

        public void SetServiceProvider(IServiceProvider serviceProvider)
        {
            throw new NotImplementedException();
        }

        private void NewAssetBundle(object sender, RoutedEventArgs e) => OnBundleLoaded?.Invoke([]);

        private void NewScene(object sender, RoutedEventArgs e)
        {
            var scene = new Scene();
            scene.Systems.Add(new Renderer());
            var cameraCollection = new Collection();
            cameraCollection.Systems.Add(new Camera());
            var camera = new Entity { Name = "Main Camera" };
            camera.AddComponent(new Transform());
            camera.AddComponent(new CameraState
            {
                Viewport = new Viewport(CameraProjections.Orthographic,
                    new Vector2I(1280, 720), 1, -10, 10)
            });
            cameraCollection.Entities.Add(camera);
            scene.Collections.Add("camera", cameraCollection);
            AssetBundle bundle = [];
            bundle.Serialize(scene);
            OnBundleLoaded?.Invoke(bundle);
        }

        private void NewLocalizationTable(object sender, RoutedEventArgs e)
        {
            var table = new LocalizationTable();
            AssetBundle bundle = [];
            bundle.Serialize(table);
            OnBundleLoaded?.Invoke(bundle);
        }
        
        
        private void OpenAssetBundle(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog()
            {
                Multiselect = false
            };
            if (dialog.ShowDialog() is not true) return;
            try
            {
                var (bundle, type) = AssetManager.Deserialize(dialog.FileName);
                if (bundle == null) 
                    throw new NullReferenceException("Bundle is empty!");
                OnBundleLoaded?.Invoke(bundle);
                _type = type;
                _path = dialog.FileName;
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message, 
                    "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
        }

        private void SaveAssetBundle(object sender, RoutedEventArgs e)
        {
            if (_path == null)
            {
                SaveAssetBundleAs(sender, e);
                return;
            }
            var bundle = OnBundleSaved?.Invoke();
            if (bundle == null)
            {
                MessageBox.Show(
                    "Bundle is empty!", 
                    "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                return;
            }
            
            if (_type == null)
            {
                var dialog = new ComboDialog("Select file type", [
                
                ]);
                if (dialog.ShowDialog() is not true) return;
                _type = (string) dialog.SelectedValue!;
            }
            File.WriteAllBytes(_path, AssetPacker.GetAssetBundleSerializer(_type).Serialize(bundle));
            OnBundleClosed?.Invoke();
        }

        private void SaveAssetBundleAs(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog();
            if (dialog.ShowDialog() is not true) return;
            try
            {
                _path = dialog.FileName;
                SaveAssetBundle(sender, e);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message, 
                    "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
        }

        private void LoadRecent(object sender, MouseEventArgs e)
        {
            
        }
    }
}
