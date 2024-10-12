using IgdrasilEditorLite.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IgdrasilEditorLite.Views.Elements
{
    /// <summary>
    /// Логика взаимодействия для HexEditor.xaml
    /// </summary>
    public partial class HexEditor : FileControl
    {
        public HexEditor(string path) : base(path)
        {
            InitializeComponent();
        }
    }
}
