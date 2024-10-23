using System.Windows.Controls;

namespace IgdrasilEditorLite.Views.Elements.Editor
{
    public partial class TextEditor : EditorControl
    {
        public TextEditor(ContentControl root, Grid inspector, string path) : base(root, inspector, path)
        {
            InitializeComponent();
        }

        public override void OnShow() { }

        public override void OnHide() { }
    }
}
