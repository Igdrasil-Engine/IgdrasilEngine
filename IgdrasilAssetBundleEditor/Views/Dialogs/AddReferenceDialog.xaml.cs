using System.Windows.Controls;
using Wpf.Ui.Appearance;

namespace IgdrasilAssetBundleEditor.Views.Dialogs
{
    public partial class AddReferenceDialog
    {
        public AddReferenceDialog(IEnumerable<string> items)
        {
            SystemThemeWatcher.Watch(this);
            
            InitializeComponent();
            TitleBar.Title = Title = "Add Reference";
            
            TypeResult.ItemsSource = items;
            TypeResult.SelectedIndex = 0;
        }

        public string SelectedName { get; private set; }
        public string SelectedType { get; private set; }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OnAccept(object sender, RoutedEventArgs e)
        {
            SelectedName = NameResult.Text;
            SelectedType = (string) TypeResult.SelectedValue;
            DialogResult = true;
            Close();
        }
    }
}
