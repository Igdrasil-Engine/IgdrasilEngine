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
using IgdrasilEditorLite.Models;
using TabControl = IgdrasilEditorLite.Models.TabControl;

namespace IgdrasilEditorLite.Views.Elements
{
    /// <summary>
    /// Логика взаимодействия для LocalizationEditor.xaml
    /// </summary>
    public partial class LocalizationTableEditor : TabControl
    {
        public LocalizationTableEditor(string path, ContentControl root) : base(path, root)
        {
            InitializeComponent();
        }
    }
}
