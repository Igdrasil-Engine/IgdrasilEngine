using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using IgdrasilAuto.Engine;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Core.Contexts;
using Silk.NET.Windowing;
using UI.SyntaxBox;
using WindowState = Silk.NET.Windowing.WindowState;

namespace IgdrasilEditorLite.Views.Elements
{
    public class IgdrasilEngineWindowHost : HwndHost
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        private const int GWL_STYLE = -16;
        private const long WS_CHILD = 0x40000000L;


        
        public string SceneName
        {
            get => (string)GetValue(SceneNameProperty) ?? "";
            set => SetValue(SceneNameProperty, value);
        }
        public static readonly DependencyProperty SceneNameProperty = DependencyProperty.RegisterAttached(
            nameof(SceneName),
            typeof(string),
            typeof(IgdrasilEngineWindowHost),
            new PropertyMetadata("", OnSceneNameChanged)
        );

        private static void OnSceneNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var host = (IgdrasilEngineWindowHost)sender;
            host._sceneName = (string)e.NewValue;
        }
        
        public bool Debug
        {
            get => GetValue(DebugProperty) is true;
            set => SetValue(DebugProperty, value);
        }
        public static readonly DependencyProperty DebugProperty = DependencyProperty.RegisterAttached(
            nameof(Debug),
            typeof(bool),
            typeof(IgdrasilEngineWindowHost),
            new PropertyMetadata(false, OnDebugChanged)
        );

        private static void OnDebugChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var host = (IgdrasilEngineWindowHost)sender;
            host._debug = e.NewValue is true;
        }

        private string _sceneName = "";
        private bool _debug;

        public bool IsLoaded { get; private set; }

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            var options = WindowOptions.Default;
            options.ShouldSwapAutomatically = false;
            // options.IsContextControlDisabled = true;
            options.WindowState = WindowState.Normal;
            options.WindowBorder = WindowBorder.Hidden;
            IgdrasilLoader.Options = options;
            IgdrasilLoader.StartScene = _sceneName;
            IgdrasilLoader.IsDebug = _debug;
            Task.Run(() => IgdrasilLoader.Run(IgdrasilLoader.LoadAssets()));
            
            INativeWindow? native;
            do {
                native = IgdrasilEngine.Engine.IgdrasilEngine.Window?.Window.Native;
            } while (native == null);
            
            if ((native.Kind & NativeWindowFlags.Win32) == NativeWindowFlags.Win32)
            {
                var hwnd = native.Win32!.Value.Hwnd;
                SetParent(hwnd, hwndParent.Handle); 
                SetWindowLongPtr(hwnd, GWL_STYLE, new IntPtr(WS_CHILD));
                IsLoaded = true;
                return new HandleRef(this, hwnd);
            }
            throw new ArgumentOutOfRangeException(nameof(native.Kind), native.Kind, "Not supported window type!");
        }
        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            IgdrasilEngine.Engine.IgdrasilEngine.Exit();
        }

        public void Close()
        {
            IgdrasilEngine.Engine.IgdrasilEngine.Exit();
        }
    }
}
