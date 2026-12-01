using System;
using System.Threading;
using System.Windows.Automation;

namespace NamozMonitor
{
    /// <summary>How much of the widget is shown, from the widest to the narrowest.</summary>
    public enum WidgetLevel { Full, NoSpeed, PrayerOnly, Hidden }

    /// <summary>
    /// Finds where the app buttons on the taskbar end, so that the widget never covers them.
    /// The Windows 11 taskbar is drawn in XAML and has no window per button,
    /// so UI Automation is the only way to get their positions.
    /// </summary>
    public sealed class TaskbarSpace
    {
        sealed class Edges
        {
            public double AppsRight, WidgetsLeft;
        }

        static readonly Edges Unknown = new Edges { AppsRight = double.MinValue, WidgetsLeft = double.MaxValue };

        volatile Edges edges = Unknown;
        int busy;

        /// <summary>Right edge of the last app button in screen pixels; double.MinValue if unknown.</summary>
        public double AppsRight { get { return edges.AppsRight; } }

        /// <summary>
        /// Left edge of the weather button when it sits next to the tray (left-aligned taskbar);
        /// double.MaxValue otherwise.
        /// </summary>
        public double WidgetsLeft { get { return edges.WidgetsLeft; } }

        /// <summary>
        /// Re-reads the taskbar on a background thread: the calls go to Explorer
        /// and must not freeze the UI when it is busy.
        /// </summary>
        public void Refresh(IntPtr taskbar, double barMiddle, double trayLeft)
        {
            if (Interlocked.Exchange(ref busy, 1) == 1) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { edges = Read(taskbar, barMiddle, trayLeft); }
                catch (Exception ex)
                {
                    // Explorer may be restarting; the last known positions stay in use
                    ErrorLog.Write(ex);
                }
                finally { Interlocked.Exchange(ref busy, 0); }
            });
        }

        static Edges Read(IntPtr taskbar, double barMiddle, double trayLeft)
        {
            var result = new Edges { AppsRight = double.MinValue, WidgetsLeft = double.MaxValue };
            var cache = new CacheRequest();
            cache.Add(AutomationElement.ClassNameProperty);
            cache.Add(AutomationElement.AutomationIdProperty);
            cache.Add(AutomationElement.BoundingRectangleProperty);
            AutomationElementCollection buttons;
            using (cache.Activate())
            {
                buttons = AutomationElement.FromHandle(taskbar).FindAll(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
            }
            foreach (AutomationElement button in buttons)
            {
                var r = button.Cached.BoundingRectangle;
                if (r.IsEmpty || r.Width <= 0 || r.Left >= trayLeft) continue;
                if (button.Cached.AutomationId == "WidgetsButton")
                {
                    if (r.Left > barMiddle) result.WidgetsLeft = Math.Min(result.WidgetsLeft, r.Left);
                    continue;
                }
                // Tray icons are skipped by position; they start at the tray edge
                if (button.Cached.ClassName.StartsWith("SystemTray.", StringComparison.Ordinal)) continue;
                result.AppsRight = Math.Max(result.AppsRight, r.Right);
            }
            return result;
        }

        /// <summary>
        /// The widest level that fits into the free space.
        /// speedWidth and loadWidth are the widths of the parts that can be dropped.
        /// All values must use the same unit.
        /// </summary>
        public static WidgetLevel Fit(double free, double fullWidth, double speedWidth, double loadWidth)
        {
            if (fullWidth <= free) return WidgetLevel.Full;
            if (fullWidth - speedWidth <= free) return WidgetLevel.NoSpeed;
            if (fullWidth - speedWidth - loadWidth <= free) return WidgetLevel.PrayerOnly;
            return WidgetLevel.Hidden;
        }
    }
}
