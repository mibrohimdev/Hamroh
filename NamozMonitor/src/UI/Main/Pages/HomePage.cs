using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Core.Monitoring;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Core.Ramadan;
using NamozMonitor.Infrastructure.Monitoring;
using NamozMonitor.Infrastructure.Storage;
using NamozMonitor.Localization;
using NamozMonitor.UI.Charts;

namespace NamozMonitor.UI.Main.Pages
{
    /// <summary>Countdown to the next prayer, today's times and a short system overview.</summary>
    sealed class HomePage : Page
    {
        readonly Settings settings;
        readonly TrafficLog traffic;
        readonly HeroBackground hero;
        readonly PrayerTiles tiles;
        readonly Ring heroRing, cpuRing, ramRing;
        readonly AreaGraph graph;

        public HomePage(Settings settings, TrafficLog traffic, UsageHistory history)
            : base("HomePage.xaml", "NavHome")
        {
            this.settings = settings;
            this.traffic = traffic;
            hero = new HeroBackground(Find<Border>("Hero"));
            tiles = new PrayerTiles(Find<UniformGrid>("PrayerList"));
            heroRing = CountdownRing();
            cpuRing = SmallRing("CpuRing", "Accent");
            ramRing = SmallRing("RamRing", "Second");
            graph = new AreaGraph(history.Down, history.Up);
            Find<Border>("HomeGraph").Child = graph;
        }

        Ring CountdownRing()
        {
            var ring = new Ring { Thickness = 8 };
            ring.SetValue(Ring.StrokeProperty, Brushes.White);
            ring.SetValue(Ring.TrackProperty, new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)));
            Find<Border>("HeroRing").Child = ring;
            return ring;
        }

        Ring SmallRing(string host, string brush)
        {
            var ring = new Ring();
            ring.SetResourceReference(Ring.StrokeProperty, brush);
            ring.SetResourceReference(Ring.TrackProperty, "Track");
            Find<Border>(host).Child = ring;
            return ring;
        }

        public override void ApplyLanguage()
        {
            tiles.ApplyLanguage();
        }

        public override void Render(DashboardState state, SystemStats stats)
        {
            RenderCountdown(state);
            RenderFast(state.Now, state.Fast);
            tiles.Show(state.Today, state.Status.Current);
            RenderSystem(state.Now, stats);
        }

        void RenderCountdown(DashboardState state)
        {
            var status = state.Status;
            hero.Show(status.Current);

            string next = L.Prayer(status.Next);
            Text("DateText").Text = L.CityName(settings.City) + " · " + state.Now.ToString("dd.MM.yyyy") + " · " +
                                    PrayerMessages.HijriDate(state.Now, settings.HijriOffset);
            Text("CurrentText").Text =
                (status.Current < 0 ? L.T("BetweenPrayers") : L.F("CurrentPrayer", L.Prayer(status.Current))) +
                " · " + L.F("UntilPrayer", next);
            Text("CountdownText").Text = PrayerTimeText.Countdown(status.NextTime - state.Now, true);
            Text("NextText").Text = next + " — " + status.NextTime.ToString("HH:mm");
            Text("ClockText").Text = state.Now.ToString("HH:mm:ss");
            Text("PercentText").Text = L.F("Elapsed", (status.Progress * 100).ToString("0"));
            heroRing.Value = status.Progress;
        }

        /// <summary>Card shown only during Ramadan (and on the eve of day 1).</summary>
        void RenderFast(DateTime now, Fast fast)
        {
            Find<Border>("RamadanCard").Visibility = fast == null ? Visibility.Collapsed : Visibility.Visible;
            if (fast == null) return;
            Text("RamadanDay").Text = L.F("RamadanDay", fast.Day);
            Text("RamadanTimes").Text = L.F("FastTimes", fast.SaharEnd.ToString("HH:mm"), fast.IftarTime.ToString("HH:mm"));
            Text("RamadanLabel").Text = PrayerMessages.FastLabel(fast);
            Text("RamadanCountdown").Text = PrayerTimeText.Countdown(fast.Target - now, true);
        }

        void RenderSystem(DateTime now, SystemStats stats)
        {
            Text("CpuText").Text = DisplayText.Percent(stats.Cpu);
            cpuRing.Value = stats.Cpu / 100;
            Text("CpuDetail").Text = L.F("Cores", Environment.ProcessorCount);
            Text("RamText").Text = DisplayText.Percent(stats.RamPercent);
            ramRing.Value = stats.RamPercent / 100;
            Text("RamDetail").Text = DisplayText.RamUsage(stats);

            Text("NetState").Text = L.T(stats.Online ? "Online" : "Offline");
            Text("DownText").Text = "↓ " + ByteFormat.Speed(stats.DownBytesPerSec, settings.Bits);
            Text("UpText").Text = "↑ " + ByteFormat.Speed(stats.UpBytesPerSec, settings.Bits);
            Text("TrafficText").Text = L.T("Today") + ":  " + DisplayText.Traffic(traffic.Day(now)) +
                                       "\n" + L.T("ThisMonth") + ":  " + DisplayText.Traffic(traffic.Month(now));
            graph.InvalidateVisual();
        }
    }
}
