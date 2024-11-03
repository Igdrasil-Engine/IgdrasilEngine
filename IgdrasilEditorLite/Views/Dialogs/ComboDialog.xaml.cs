using Silk.NET.Vulkan;
using Wpf.Ui.Controls;

namespace IgdrasilEditorLite.Views.Dialogs
{
    public partial class ComboDialog
    {
        public ComboDialog(string title, IEnumerable<object> items, DataTemplate template)
        {
            InitializeComponent();
            Title = title;
            TitleBar.Title = title;
            
            Result.ItemsSource = items;
            Result.SelectedIndex = 0;
            Result.ItemTemplate = template;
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
