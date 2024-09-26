using Silk.NET.Windowing;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using IgdrasilAuto.Engine;
using Silk.NET.Core.Contexts;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using WindowState = Silk.NET.Windowing.WindowState;

namespace IgdrasilEditorLite.Views
{
    public class IgdrasilEngineWindowHost : HwndHost
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        private const int GWL_STYLE = -16;
        private const long WS_CHILD = 0x40000000L;

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            var options = WindowOptions.Default;
            // options.IsContextControlDisabled = true;
            // options.ShouldSwapAutomatically = true;
            options.WindowState = WindowState.Normal;
            IgdrasilLoader.Options = options;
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
                return new HandleRef(this, hwnd);
            }
            throw new ArgumentOutOfRangeException(nameof(native.Kind), native.Kind, "Not supported window type!");
        }

        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            IgdrasilEngine.Engine.IgdrasilEngine.Close();
        }

    }
}
