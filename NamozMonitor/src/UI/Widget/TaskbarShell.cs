using System;
using System.Runtime.InteropServices;
using System.Text;

namespace NamozMonitor.UI.Widget
{
    /// <summary>Win32 calls about the taskbar and the position of windows over it.</summary>
    static class TaskbarShell
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        public delegate void WinEventProc(IntPtr hook, uint evt, IntPtr hwnd, int idObject, int idChild, uint thread, uint time);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hwnd);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int GetClassName(IntPtr hwnd, StringBuilder name, int max);
        [DllImport("user32.dll")]
        static extern int GetSystemMetrics(int index);
        [DllImport("user32.dll")]
        static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr module, WinEventProc proc, uint pid, uint tid, uint flags);
        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hook);

        static readonly IntPtr TopMost = new IntPtr(-1);
        const uint NoSize = 0x1, NoMove = 0x2, NoActivate = 0x10;
        const uint ForegroundEvent = 3;
        const int ScreenWidth = 0, ScreenHeight = 1;

        /// <summary>
        /// The primary taskbar and the left edge of its tray area.
        /// False if there is no taskbar or it is hidden.
        /// </summary>
        public static bool TryGetTaskbar(out IntPtr taskbar, out RECT bar, out int trayLeft)
        {
            trayLeft = 0;
            bar = new RECT();
            taskbar = FindWindow("Shell_TrayWnd", null);
            if (taskbar == IntPtr.Zero || !GetWindowRect(taskbar, out bar)) return false;
            if (bar.Top >= GetSystemMetrics(ScreenHeight) - 4) return false;

            trayLeft = bar.Right - 300;
            IntPtr notify = FindWindowEx(taskbar, IntPtr.Zero, "TrayNotifyWnd", null);
            RECT tray;
            if (notify != IntPtr.Zero && GetWindowRect(notify, out tray) && tray.Left > bar.Left) trayLeft = tray.Left;
            return true;
        }

        /// <summary>A video or game covering the whole screen, other than the given window.</summary>
        public static bool IsFullScreenAppActive(IntPtr own)
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == own) return false;
            var name = new StringBuilder(64);
            GetClassName(fg, name, name.Capacity);
            string cls = name.ToString();
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "XamlExplorerHostIslandWindow") return false;
            RECT r;
            if (!GetWindowRect(fg, out r)) return false;
            return r.Left <= 0 && r.Top <= 0 &&
                   r.Right >= GetSystemMetrics(ScreenWidth) && r.Bottom >= GetSystemMetrics(ScreenHeight);
        }

        public static void MoveTopMost(IntPtr hwnd, int x, int y)
        {
            SetWindowPos(hwnd, TopMost, x, y, 0, 0, NoSize | NoActivate);
        }

        public static void BringToTop(IntPtr hwnd)
        {
            SetWindowPos(hwnd, TopMost, 0, 0, 0, 0, NoSize | NoMove | NoActivate);
        }

        /// <summary>The caller must keep a reference to the callback while the hook is active.</summary>
        public static IntPtr HookForegroundChange(WinEventProc callback)
        {
            return SetWinEventHook(ForegroundEvent, ForegroundEvent, IntPtr.Zero, callback, 0, 0, 0);
        }
    }
}
