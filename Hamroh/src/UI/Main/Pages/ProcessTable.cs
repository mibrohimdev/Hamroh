using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Core.Monitoring;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>The apps that use the most RAM or CPU.</summary>
    sealed class ProcessTable : ILocalized, IDisposable
    {
        const int Rows = 12;
        const int SortByCpu = 1;

        readonly ProcessMonitor processes = new ProcessMonitor();
        readonly TextBlock[][] cells = new TextBlock[Rows][];
        readonly TextBlock header = new TextBlock();
        readonly Stopwatch age = new Stopwatch();
        readonly ChoiceBox sort;
        readonly ComboBox sortBox;

        public ProcessTable(StackPanel list, ComboBox sortBox, Action sortChanged)
        {
            this.sortBox = sortBox;
            sort = new ChoiceBox(sortBox,
                () => new[] { L.T("SortRam"), L.T("SortCpu") },
                () => Math.Max(0, sortBox.SelectedIndex),
                index =>
                {
                    age.Reset();
                    sortChanged();
                });

            list.Children.Add(Row(header, new TextBlock { Text = "CPU" }, new TextBlock { Text = "RAM" }, true));
            for (int i = 0; i < Rows; i++)
            {
                cells[i] = new[]
                {
                    new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis },
                    new TextBlock(),
                    new TextBlock()
                };
                list.Children.Add(Row(cells[i][0], cells[i][1], cells[i][2], false, i % 2 == 0));
            }
        }

        public void ApplyLanguage()
        {
            header.Text = L.T("ProcessName");
            sort.Refresh();
        }

        static UIElement Row(TextBlock name, TextBlock cpu, TextBlock memory, bool header, bool tinted = false)
        {
            var row = new Grid();
            double[] widths = { 0, 80, 100 };
            var columns = new[] { name, cpu, memory };
            for (int i = 0; i < columns.Length; i++)
            {
                row.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = i == 0 ? new GridLength(1, GridUnitType.Star) : new GridLength(widths[i])
                });
                columns[i].FontSize = header ? 13 : 15;
                if (i > 0) columns[i].TextAlignment = TextAlignment.Right;
                if (header) columns[i].SetResourceReference(TextBlock.ForegroundProperty, "SubText");
                Grid.SetColumn(columns[i], i);
                row.Children.Add(columns[i]);
            }
            var frame = new Border
            {
                Child = row, CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 0, 6, 0)
            };
            if (tinted) frame.SetResourceReference(Border.BackgroundProperty, "RowAlt");
            return frame;
        }

        /// <summary>Samples at most once every 2 seconds.</summary>
        public void Render()
        {
            if (age.IsRunning && age.ElapsedMilliseconds < 1900) return;
            var items = processes.Sample();
            age.Restart();

            // Sort by RAM until CPU usage has been measured
            bool byCpu = sortBox.SelectedIndex == SortByCpu && processes.HasCpu;
            items.Sort((a, b) => byCpu ? b.Cpu.CompareTo(a.Cpu) : b.Memory.CompareTo(a.Memory));

            for (int i = 0; i < Rows; i++)
            {
                var row = cells[i];
                if (i >= items.Count)
                {
                    row[0].Text = row[1].Text = row[2].Text = "";
                    continue;
                }
                var p = items[i];
                row[0].Text = p.Count > 1 ? p.Name + " (" + p.Count + ")" : p.Name;
                row[0].ToolTip = row[0].Text;
                row[1].Text = processes.HasCpu ? p.Cpu.ToString("0.0") + "%" : "…";
                row[2].Text = ByteFormat.Size(p.Memory);
            }
        }

        public void Dispose()
        {
            processes.Dispose();
        }
    }
}
