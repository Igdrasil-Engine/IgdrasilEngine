using System.Windows.Controls;

namespace IgdrasilEditorLite.Views.Elements.Editor
{
    public partial class HexEditor : EditorControl
    {
        public HexEditor(ContentControl root, Grid inspector, string path) : base(root, inspector, path)
        {
            InitializeComponent();
            
        }
        public override void OnShow() =>
            Hex.FileName = Path;
        public override void OnHide() =>
            Hex.FileName = null;
    }
}
