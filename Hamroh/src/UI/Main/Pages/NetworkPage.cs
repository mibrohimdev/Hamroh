using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Core.Monitoring;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Network;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Charts;
using Hamroh.UI.Main.Sections;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>Live speed, traffic history, the monthly data limit and connections.</summary>
    sealed class NetworkPage : Page
    {
        readonly SettingsStore store;
        readonly TrafficLog traffic;
        readonly UsageHistory history;
        readonly AreaGraph liveGraph;
        readonly BarChart chart = new BarChart();
        readonly ChoiceBox range;
        readonly LimitSection limit;
        readonly ConnectionList connections;
        readonly BlockedList blocked;
        readonly HistoryList records;
        readonly HistorySection historySettings;
        readonly RadioButton historyTab;
        readonly RadioButton connectionsTab;
        int selectedRange;

        public NetworkPage(SettingsStore store, TrafficLog traffic, UsageHistory history,
            ConnectionHistory connectionHistory, TrustedPrograms trusted, TrafficCounter counter,
            UiEvents events)
            : base("NetworkPage.xaml", "NavNetwork")
        {
            this.store = store;
            this.traffic = traffic;
            this.history = history;
            liveGraph = new AreaGraph(history.Down, history.Up);
            Find<Border>("LiveGraph").Child = liveGraph;
            Find<Border>("HistoryChart").Child = chart;
            range = new ChoiceBox(Find<ComboBox>("RangeBox"),
                () => new[] { L.T("ByDay"), L.T("ByWeek"), L.T("ByMonth") },
                () => selectedRange,
                index =>
                {
                    selectedRange = index;
                    events.OnRefreshRequested();
                });
            var context = new SettingsContext { Store = store, Root = Root, Events = events };
            limit = new LimitSection(context);
            historySettings = new HistorySection(context);
            records = new HistoryList(Root, connectionHistory, counter, store.Settings);
            historyTab = Find<RadioButton>("TabHistory");
            historyTab.Checked += delegate { records.Show(); };
            var actions = new BlockActions(Root);
            connections = new ConnectionList(Root, actions, trusted);
            blocked = new BlockedList(Root, actions, connectionHistory);
            Find<RadioButton>("TabBlocked").Checked += delegate { blocked.Reload(); };
            connectionsTab = Find<RadioButton>("TabConnections");
            // The list is filled right away, not at the next tick
            connectionsTab.Checked += delegate { events.OnRefreshRequested(); };
            Tabs.Wire(Root, "Traffic", "Limit", "Connections", "History", "Blocked");
        }

        public override void ApplyLanguage()
        {
            range.Refresh();
            limit.ApplyLanguage();
            historySettings.ApplyLanguage();
            records.ApplyLanguage();
            connections.ApplyLanguage();
            blocked.ApplyLanguage();
        }

        public override void Render(DashboardState state, SystemStats stats)
        {
            bool bits = store.Settings.Bits;
            Text("LiveText").Text = "↓ " + ByteFormat.Speed(stats.DownBytesPerSec, bits) +
                                    "    ↑ " + ByteFormat.Speed(stats.UpBytesPerSec, bits);
            Text("TotalsText").Text = L.T("Today") + ":  " + DisplayText.Traffic(traffic.Day(state.Now)) +
                                      "\n" + L.T("ThisMonth") + ":  " + DisplayText.Traffic(traffic.Month(state.Now));
            liveGraph.InvalidateVisual();
            RenderHistory(state.Now);
            RenderLimit(state.Now);
            if (connectionsTab.IsChecked == true) connections.Refresh(state.Now);
            if (historyTab.IsChecked == true) records.Refresh(state.Now);
        }

        void RenderHistory(DateTime now)
        {
            TrafficPeriod[] periods =
                selectedRange == 1 ? TrafficHistory.Weekly(traffic.Day, now, 12) :
                selectedRange == 2 ? TrafficHistory.Monthly(traffic.Day, now, 12) :
                TrafficHistory.Daily(traffic.Day, now, 30);

            var down = new long[periods.Length];
            var up = new long[periods.Length];
            var texts = new string[periods.Length];
            var sum = new Traffic();
            long max = 0;
            for (int i = 0; i < periods.Length; i++)
            {
                Traffic t = periods[i].Traffic;
                down[i] = t.Down;
                up[i] = t.Up;
                texts[i] = Label(periods[i]) + "\n" + DisplayText.Traffic(t);
                sum.Down += t.Down;
                sum.Up += t.Up;
                max = Math.Max(max, t.Total);
            }
            chart.SetBars(down, up, texts);
            Text("ChartMax").Text = ByteFormat.Size(max);
            Text("ChartFirst").Text = Label(periods[0]);
            Text("ChartLast").Text = Label(periods[periods.Length - 1]);
            Text("PeriodText").Text = L.T("PeriodTotal") + ": " + ByteFormat.Size(sum.Total) +
                                      "  (" + DisplayText.Traffic(sum) + ")";
        }

        string Label(TrafficPeriod period)
        {
            if (selectedRange == 2) return period.First.ToString("MM.yyyy", CultureInfo.InvariantCulture);
            if (selectedRange == 1) return Day(period.First) + " – " + Day(period.Last);
            return Day(period.First);
        }

        static string Day(DateTime date)
        {
            return date.ToString("dd.MM", CultureInfo.InvariantCulture);
        }

        void RenderLimit(DateTime now)
        {
            var settings = store.Settings;
            var status = LimitStatus.Compute(traffic.Day, now, settings.LimitStartDay, settings.LimitGb);
            bool on = status.Limit > 0;

            Text("LimitUsedText").Text = on
                ? L.F("LimitUsed", ByteFormat.Size(status.Used), ByteFormat.Size(status.Limit),
                      Math.Floor(status.Percent).ToString("0"))
                : L.T("LimitOff");
            var bar = Find<ProgressBar>("LimitBar");
            bar.Value = Math.Min(100, status.Percent);
            bar.Visibility = on ? Visibility.Visible : Visibility.Collapsed;

            Show("LimitLeftText", on, !on ? "" : status.Used > status.Limit
                ? L.F("LimitOver", ByteFormat.Size(status.Used - status.Limit))
                : L.F("LimitLeft", ByteFormat.Size(status.Remaining)));
            Show("LimitPeriodText", on, L.F("LimitPeriod", Day(status.Cycle.First), Day(status.Cycle.Last), status.DaysLeft));
            Show("LimitForecastText", on && status.Forecast > 0, L.F("LimitForecast", ByteFormat.Size(status.Forecast)));
        }

        void Show(string name, bool visible, string text)
        {
            var block = Text(name);
            block.Text = text;
            block.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
