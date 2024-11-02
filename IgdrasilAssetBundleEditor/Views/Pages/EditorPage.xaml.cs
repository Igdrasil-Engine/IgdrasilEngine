using IgdrasilAssetBundleEditor.ViewModels.Pages;
using IgdrasilAssetBundleEditor.Views.Windows;
using Wpf.Ui.Controls;

namespace IgdrasilAssetBundleEditor.Views.Pages
{
    public partial class EditorPage : INavigableView<EditorViewModel>
    {
        public EditorViewModel ViewModel { get; }

        public EditorPage(EditorViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;

            InitializeComponent();
            ViewModel.Inspector = Inspector;

            var window = Application.Current.MainWindow as MainWindow
                         ?? throw new InvalidOperationException();
            
            window.OnBundleLoaded += bundle => ViewModel.Load(bundle);
            window.OnBundleSaved += () => ViewModel.Save();
            window.OnBundleClosed += () => ViewModel.Close();
        }
    }
}
