using System.Windows.Controls;
using Silk.NET.Maths;

namespace IgdrasilEditorLite.Views.Pages
{
    public partial class SceneEditorPage : Page
    {
        // private readonly IgdrasilEngineWindowHost _host;

        public SceneEditorPage()
        {
            // _host = new IgdrasilEngineWindowHost();
            // _host.HorizontalAlignment = HorizontalAlignment.Stretch;
            // _host.VerticalAlignment = VerticalAlignment.Stretch;
            // _host.SizeChanged += OnRenderAreaResize;
            InitializeComponent();
            Application.Current.MainWindow?.Hide();
            Application.Current.MainWindow?.Show();
            // RenderHost.Content = _host;
        }

        private void OnRenderAreaResize(object sender, SizeChangedEventArgs e)
        {
            IgdrasilEngine.Engine.IgdrasilEngine.Window!.Window.Size = new Vector2D<int>(
                (int)e.NewSize.Width, 
                (int)e.NewSize.Height
            );
        }
    }
}
