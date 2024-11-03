using System.Windows.Controls;

namespace IgdrasilEditorLite.Views.Elements.Editor
{
    /// <summary>
    /// Логика взаимодействия для LocalizationEditor.xaml
    /// </summary>
    public partial class LocalizationTableEditor : EditorControl
    {
        public LocalizationTableEditor(ContentControl root, Grid inspector, string path) : base(root, inspector, path)
        {
            InitializeComponent();
        }
    }
}
