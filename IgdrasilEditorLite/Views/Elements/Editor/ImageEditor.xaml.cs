using System.Windows.Controls;

namespace IgdrasilEditorLite.Views.Elements.Editor
{
    public partial class ImageEditor : EditorControl
    {
        public ImageEditor(ContentControl root, Grid inspector, string path) : base(root, inspector, path)
        {
            InitializeComponent();
        }
    }
}
