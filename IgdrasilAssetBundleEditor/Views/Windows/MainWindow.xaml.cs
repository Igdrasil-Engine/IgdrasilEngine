using System.IO;
using System.Windows.Forms;
using IgdrasilAssetBundleEditor.Helpers;
using IgdrasilAssetBundleEditor.ViewModels.Windows;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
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
using MessageBox = System.Windows.Forms.MessageBox;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;

namespace IgdrasilAssetBundleEditor.Views.Windows
{
    public partial class MainWindow : INavigationWindow
    {
        public event Action<AssetBundle>? OnBundleLoading;
        public event Func<AssetBundle?>? OnBundleSaving;
        public event Action? OnBundleClosing;
        
        private string? _path;
        private string? _type;
        
        public MainWindowViewModel ViewModel { get; }

        public MainWindow(
            MainWindowViewModel viewModel,
            IPageService pageService,
            INavigationService navigationService
        )
        {
            var dialog = new AuthDialog();
            if (dialog.ShowDialog() is not true)
            {
                Application.Current.Shutdown();
                return;
            }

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

        private void NewAssetBundle(object sender, RoutedEventArgs e) => OnBundleLoading?.Invoke([]);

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
            OnBundleLoading?.Invoke(bundle);
        }

        private void NewLocalizationTable(object sender, RoutedEventArgs e)
        {
            var table = new LocalizationTable<string>();
            AssetBundle bundle = [];
            bundle.Serialize(table);
            OnBundleLoading?.Invoke(bundle);
        }
        
        
        private void OpenAssetBundle(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Multiselect = false,
                Filter = "All Files (*.*)|*.*|Assets (*.asset)|*.asset|Scenes (*.scene)|*.scene|Localization (*.lang)|*.lang"
            };
            if (dialog.ShowDialog() is not true) return;
            try
            {
                var (bundle, type) = AssetManager.Deserialize(dialog.FileName);
                if (bundle == null) 
                    throw new NullReferenceException("Bundle is empty!");
                OnBundleLoading?.Invoke(bundle);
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
            var bundle = OnBundleSaving?.Invoke();
            if (bundle == null)
            {
                MessageBox.Show(
                    "Open file before saving!", 
                    "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                return;
            }
            
            if (_path == null)
            {
                SaveAssetBundleAs(sender, e);
                return;
            }
            
            if (_type == null)
            {
                var dialog = new ComboDialog("Serializer...", [
                    "Binary", "JSON", "Property", "XML", "YAML"
                ]);
                if (dialog.ShowDialog() is not true) return;
                _type = (string) dialog.SelectedValue!;
            }

            using var stream = File.Open(_path, FileMode.Create);
            stream.Write(AssetPacker.GetAssetBundleSerializer(_type).Serialize(bundle));
        }

        private void SaveAssetBundleAs(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "All Files (*.*)|*.*|Assets (*.asset)|*.asset|Scenes (*.scene)|*.scene|Localization (*.lang)|*.lang"
            };
            if (saveFileDialog.ShowDialog() is not true) return;
            try
            {
                _path = saveFileDialog.FileName;
                var dialog = new ComboDialog("Serializer...", [
                    "Binary", "JSON", "Property", "XML", "YAML"
                ]);
                if (dialog.ShowDialog() is not true) return;
                _type = (string) dialog.SelectedValue!;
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

        private void CloseAssetBundle(object sender, RoutedEventArgs e)
        {
            _path = null;
            _type = null;
            OnBundleClosing?.Invoke();
        }
    }
}
