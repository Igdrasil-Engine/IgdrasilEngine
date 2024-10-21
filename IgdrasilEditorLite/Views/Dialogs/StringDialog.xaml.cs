using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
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
