using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Hamroh.Core.Configuration;
using Hamroh.Core.Monitoring;
using Hamroh.Core.Network;
using Hamroh.Core.Prayers;
using Hamroh.Core.Ramadan;
using Hamroh.Core.Reminders;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Charts;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>Countdown to the next prayer, today's times and a short system overview.</summary>
    sealed class HomePage : Page
    {
        readonly Settings settings;
        readonly TrafficLog traffic;
        readonly Planner planner;
        readonly Func<DateTime, DateTime[]> prayerTimes;
        readonly HeroBackground hero;
        readonly PrayerTiles tiles;
        readonly Ring heroRing, cpuRing, ramRing;
        readonly AreaGraph graph;

        public HomePage(Settings settings, TrafficLog traffic, UsageHistory history, Planner planner,
            Func<DateTime, DateTime[]> prayerTimes, UiEvents events)
            : base("HomePage.xaml", "NavHome")
        {
            this.settings = settings;
            this.traffic = traffic;
            this.planner = planner;
            this.prayerTimes = prayerTimes;
            Find<Button>("HomeAddButton").Click += delegate { events.OnReminderRequested(null); };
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
            ring.SetResourceReference(Ring.StrokeProperty, "HeroText");
            ring.SetResourceReference(Ring.TrackProperty, "HeroTrack");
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
            tiles.Show(state.Today, state.Status.Current, state.Status.Next);
            RenderPlans(state.Now);
            Find<FrameworkElement>("SystemCards").Visibility =
                settings.HideHomeSystem ? Visibility.Collapsed : Visibility.Visible;
            RenderSystem(state.Now, stats);
        }

        void RenderPlans(DateTime now)
        {
            bool show = !settings.HideHomePlans && !settings.HidePlans;
            Find<FrameworkElement>("PlansCard").Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (!show) return;

            var agenda = planner.Agenda(now, prayerTimes);
            int tasks = planner.Tasks.FindAll(t => !t.Done).Count;
            Text("HomePlansTitle").Text = L.F("HomePlans", agenda.Count, tasks);

            var lines = new List<string>();
            for (int i = 0; i < agenda.Count && i < 3; i++)
            {
                var due = agenda[i].Occurrence.Due;
                lines.Add((agenda[i].Missed ? "! " : "") +
                          (due.Date == now.Date ? ReminderText.Time(due) : ReminderText.DayAndTime(due)) + " " +
                          agenda[i].Reminder.Title);
            }
            Text("HomePlansList").Text = lines.Count == 0 ? L.T("HomeNothing") : string.Join("   ·   ", lines);
        }

        void RenderCountdown(DashboardState state)
        {
            var status = state.Status;
            hero.Show(status.Current, SystemParameters.HighContrast);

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

        /// <summary>The state of the data plan, when one is set.</summary>
        string LimitLine(DateTime now)
        {
            if (settings.LimitGb <= 0) return "";
            var status = LimitStatus.Compute(traffic.Day, now, settings.LimitStartDay, settings.LimitGb);
            return "\n" + (status.Percent >= LimitWatcher.Warning ? "! " : "") +
                   L.F("HomeLimit", Math.Floor(status.Percent).ToString("0"));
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
                                       "\n" + L.T("ThisMonth") + ":  " + DisplayText.Traffic(traffic.Month(now)) + LimitLine(now);
            graph.InvalidateVisual();
        }
    }
}
