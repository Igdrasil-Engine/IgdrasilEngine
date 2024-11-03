using System.Windows.Controls;
using Wpf.Ui.Appearance;

namespace IgdrasilAssetBundleEditor.Views.Dialogs
{
    public partial class ComboDialog
    {
        public ComboDialog(string title, IEnumerable<object> items)
        {
            SystemThemeWatcher.Watch(this);
            
            InitializeComponent();
            Title = title;
            TitleBar.Title = title;
            
            Result.ItemsSource = items;
            Result.SelectedIndex = 0;
        }

        public object? SelectedValue { get; private set; }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OnAccept(object sender, RoutedEventArgs e)
        {
            SelectedValue = Result.SelectedValue;
            DialogResult = true;
            Close();
        }
    }
}
