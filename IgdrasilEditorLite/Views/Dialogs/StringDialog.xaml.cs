using Wpf.Ui.Controls;

namespace IgdrasilEditorLite.Views.Dialogs
{
    public partial class StringDialog : FluentWindow
    {
        public StringDialog(string title)
        {
            InitializeComponent();
            Title = title;
            TitleBar.Title = title;
        }

        public string SelectedValue { get; private set; } = "";

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OnAccept(object sender, RoutedEventArgs e)
        {
            SelectedValue = Result.Text;
            DialogResult = true;
            Close();
        }
    }
}
