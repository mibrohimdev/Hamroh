using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace NamozMonitor.UI.Common
{
    /// <summary>
    /// A borderless, transparent, always-on-top window that never takes the keyboard focus
    /// and is not listed in the taskbar or Alt+Tab.
    /// </summary>
    public abstract class OverlayWindow : Window
    {
        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hwnd, int index, int value);

        const int ExStyle = -20, ToolWindow = 0x80, NoActivateStyle = 0x08000000;

        protected IntPtr Handle { get; private set; }

        protected OverlayWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ShowActivated = false;
            ResizeMode = ResizeMode.NoResize;
            Topmost = true;
            // Off-screen until it is positioned
            Left = -10000;
            Top = -10000;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            Handle = new WindowInteropHelper(this).Handle;
            SetWindowLong(Handle, ExStyle, GetWindowLong(Handle, ExStyle) | ToolWindow | NoActivateStyle);
        }
    }
}
