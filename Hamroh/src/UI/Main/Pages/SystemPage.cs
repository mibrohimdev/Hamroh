using System;
using System.Windows.Controls;
using Hamroh.Core.Configuration;
using Hamroh.Core.Monitoring;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Charts;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>CPU, RAM and network graphs and the busiest apps.</summary>
    sealed class SystemPage : Page, IDisposable
    {
        readonly Settings settings;
        readonly TrafficLog traffic;
        readonly UsageHistory history;
        readonly AreaGraph cpuGraph, ramGraph, netGraph;
        readonly ProcessTable processes;
        readonly RadioButton appsTab;

        public SystemPage(Settings settings, TrafficLog traffic, UsageHistory history, UiEvents events)
            : base("SystemPage.xaml", "NavSystem")
        {
            this.settings = settings;
            this.traffic = traffic;
            this.history = history;
            cpuGraph = new AreaGraph(history.Cpu, null) { FixedMax = 100 };
            ramGraph = new AreaGraph(history.Ram, null) { FixedMax = 100 };
            ramGraph.SetResourceReference(AreaGraph.StrokeProperty, "Second");
            netGraph = new AreaGraph(history.Down, history.Up);
            Find<Border>("CpuGraph").Child = cpuGraph;
            Find<Border>("RamGraph").Child = ramGraph;
            Find<Border>("NetGraph").Child = netGraph;
            processes = new ProcessTable(Find<StackPanel>("ProcessList"), Find<ComboBox>("SortBox"),
                events.OnRefreshRequested);
            appsTab = Find<RadioButton>("TabApps");
            appsTab.Checked += delegate { events.OnRefreshRequested(); };
            Tabs.Wire(Root, "Indicators", "Apps");
        }

        public override void ApplyLanguage()
        {
            processes.ApplyLanguage();
        }

        public override void Render(DashboardState state, SystemStats stats)
        {
            Text("CpuBigText").Text = DisplayText.Percent(stats.Cpu);
            Text("RamBigText").Text = DisplayText.Percent(stats.RamPercent) + " · " + DisplayText.RamUsage(stats);
            Text("NetBigText").Text = "↓ " + Speed(stats.DownBytesPerSec) + "    ↑ " + Speed(stats.UpBytesPerSec);
            Text("PeakText").Text =
                L.T("Peak") + ": ↓ " + Speed(history.Down.Max) + " · ↑ " + Speed(history.Up.Max) +
                "\n" + L.T("Today") + ": " + DisplayText.Traffic(traffic.Day(state.Now)) +
                "\n" + L.T("ThisMonth") + ": " + DisplayText.Traffic(traffic.Month(state.Now));
            // Processes are sampled only while their tab is open
            if (appsTab.IsChecked == true) processes.Render();
            cpuGraph.InvalidateVisual();
            ramGraph.InvalidateVisual();
            netGraph.InvalidateVisual();
        }

        string Speed(double bytesPerSec)
        {
            return ByteFormat.Speed(bytesPerSec, settings.Bits);
        }

        public void Dispose()
        {
            processes.Dispose();
        }
    }
}
