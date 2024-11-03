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
            
            window.OnBundleLoading += bundle => ViewModel.Load(bundle);
            window.OnBundleSaving += () => ViewModel.Save();
            window.OnBundleClosing += () => ViewModel.Close();
        }
    }
}
