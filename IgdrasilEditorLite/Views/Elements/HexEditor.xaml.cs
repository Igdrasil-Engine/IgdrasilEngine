using System.Windows.Controls;
using IgdrasilEditorLite.Models;

namespace IgdrasilEditorLite.Views.Elements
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
