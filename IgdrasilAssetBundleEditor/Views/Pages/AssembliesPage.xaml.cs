using IgdrasilAssetBundleEditor.ViewModels.Pages;
using Wpf.Ui.Controls;

namespace IgdrasilAssetBundleEditor.Views.Pages
{
    public partial class AssembliesPage : INavigableView<AssembliesViewModel>
    {
        public AssembliesViewModel ViewModel { get; }

        public AssembliesPage(AssembliesViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;

            InitializeComponent();
            ViewModel.Update();
        }
    }
}
