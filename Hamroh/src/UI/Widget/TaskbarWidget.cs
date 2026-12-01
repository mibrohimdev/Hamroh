using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Hamroh.Infrastructure.Platform;
using Hamroh.Infrastructure.Storage;
using Hamroh.UI.Common;

namespace Hamroh.UI.Widget
{
    /// <summary>
    /// A mini window that sits on the taskbar next to the clock.
    /// Windows 11 does not allow widgets inside the taskbar, so a transparent
    /// window is placed on top of it.
    /// </summary>
    public sealed class TaskbarWidget : OverlayWindow
    {
        readonly SettingsStore store;
        readonly WidgetContent content = new WidgetContent();
        readonly TaskbarSpace space = new TaskbarSpace();
        readonly TaskbarShell.WinEventProc foregroundHandler; // stored so that the GC does not collect it
        IntPtr hook;
        bool pressed, dragging;
        Point pressPoint;
        int offsetAtPress;
        bool? appliedDark;

        public event Action<WidgetPart> Clicked;
        WidgetPart pressedPart;

        public TaskbarWidget(SettingsStore store)
        {
            this.store = store;
            SizeToContent = SizeToContent.WidthAndHeight;
            System.Windows.Documents.Typography.SetNumeralAlignment(this, FontNumeralAlignment.Tabular);
            Content = content;

            content.MouseLeftButtonDown += OnPress;
            content.MouseMove += OnDrag;
            content.MouseLeftButtonUp += OnRelease;
            content.PreviewMouseRightButtonDown += delegate { TaskbarShell.SetForegroundWindow(Handle); };

            foregroundHandler = delegate { if (IsVisible && Opacity > 0) TaskbarShell.BringToTop(Handle); };
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            // Keeps the widget from ending up under the taskbar when the taskbar is clicked
            hook = TaskbarShell.HookForegroundChange(foregroundHandler);
        }

        protected override void OnClosed(EventArgs e)
        {
            if (hook != IntPtr.Zero) TaskbarShell.UnhookWinEvent(hook);
            base.OnClosed(e);
        }

        void OnPress(object sender, MouseButtonEventArgs e)
        {
            pressed = true;
            // Read now: with the mouse captured, the release no longer tells where it happened
            pressedPart = content.PartOf(e.OriginalSource);
            dragging = false;
            pressPoint = PointToScreen(e.GetPosition(this));
            offsetAtPress = store.Settings.WidgetOffset;
            content.CaptureMouse();
        }

        void OnDrag(object sender, MouseEventArgs e)
        {
            if (!pressed) return;
            double dx = PointToScreen(e.GetPosition(this)).X - pressPoint.X;
            if (!dragging && Math.Abs(dx) < 6) return;
            dragging = true;
            store.Settings.WidgetOffset = Math.Max(0, offsetAtPress - (int)dx);
            Reposition();
        }

        void OnRelease(object sender, MouseButtonEventArgs e)
        {
            if (!pressed) return;
            pressed = false;
            content.ReleaseMouseCapture();
            if (dragging) store.Save();
            else if (Clicked != null) Clicked(pressedPart);
        }

        public void SetValues(WidgetValues values)
        {
            bool dark = SystemAppearance.TaskbarDark;
            if (appliedDark != dark)
            {
                appliedDark = dark;
                Foreground = dark ? Brushes.White : Brushes.Black;
                content.ApplyColors(dark);
            }
            content.SetValues(values);
        }

        public void Reposition()
        {
            if (Handle == IntPtr.Zero) return;
            IntPtr taskbar;
            TaskbarShell.RECT bar, own;
            int trayLeft;
            // Hidden during a full-screen app (video, game) or when the taskbar is hidden
            if (!TaskbarShell.TryGetTaskbar(out taskbar, out bar, out trayLeft) ||
                TaskbarShell.IsFullScreenAppActive(Handle))
            {
                MoveAway();
                return;
            }

            space.Refresh(taskbar, (bar.Left + bar.Right) / 2.0, trayLeft);
            int rightEdge = (int)Math.Min(trayLeft, space.WidgetsLeft);
            // The widget never goes further left than the last app button
            int leftLimit = (int)Math.Max(bar.Left, space.AppsRight + 4);

            var source = PresentationSource.FromVisual(this);
            if (source != null)
                content.FitInto((rightEdge - 4 - leftLimit) / source.CompositionTarget.TransformToDevice.M11);
            if (content.Level == WidgetLevel.Hidden)
            {
                MoveAway();
                return;
            }
            Opacity = 1;
            IsHitTestVisible = true;
            if (!TaskbarShell.GetWindowRect(Handle, out own)) return; // the size may have just changed

            int width = own.Right - own.Left, height = own.Bottom - own.Top;
            var settings = store.Settings;
            // While dragging, the offset stops at the limit, so that dragging back responds at once
            if (dragging && pressed)
                settings.WidgetOffset = Math.Max(0, Math.Min(settings.WidgetOffset, rightEdge - width - 4 - leftLimit));
            int x = Math.Max(leftLimit, rightEdge - width - 4 - settings.WidgetOffset);
            int y = bar.Top + (bar.Bottom - bar.Top - height) / 2;
            TaskbarShell.MoveTopMost(Handle, x, y);
        }

        void MoveAway()
        {
            Opacity = 0;
            IsHitTestVisible = false;
            TaskbarShell.MoveTopMost(Handle, -10000, -10000);
        }
    }
}
