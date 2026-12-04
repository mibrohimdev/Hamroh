using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Core.Configuration;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Network;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>The history tab's list, search and clear button.</summary>
    sealed class HistoryList : ILocalized
    {
        const int Shown = 500;
        // A history that changes every few seconds would otherwise keep jumping to the top
        const int RefreshSeconds = 15;

        readonly ConnectionHistory history;
        readonly ListBox list;
        readonly TextBox search;
        readonly TextBlock status;
        readonly Button clear, count;
        readonly TextBlock countNote;
        readonly TrafficCounter counter;
        readonly Settings settings;
        int shownVersion = -1;
        DateTime lastShown = DateTime.MinValue;

        public HistoryList(FrameworkElement root, ConnectionHistory history, TrafficCounter counter,
            Settings settings)
        {
            this.counter = counter;
            this.settings = settings;
            count = (Button)root.FindName("CountBytesButton");
            countNote = (TextBlock)root.FindName("CountBytesNote");
            count.Click += delegate
            {
                if (counter.Active) counter.Stop();
                else counter.Start();
                ShowCounter();
            };
            this.history = history;
            list = (ListBox)root.FindName("HistoryRows");
            search = (TextBox)root.FindName("HistorySearch");
            status = (TextBlock)root.FindName("HistoryStatus");
            clear = (Button)root.FindName("ClearHistoryButton");
            search.TextChanged += delegate { Show(); };
            clear.Click += delegate
            {
                if (MessageBox.Show(Window.GetWindow(root), L.T("ConfirmClearHistory"), "Hamroh",
                        MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
                    return;
                history.Clear();
                Show();
            };
        }

        public void ApplyLanguage()
        {
            Show();
        }

        /// <summary>Called every second while the tab is on screen.</summary>
        public void Refresh(DateTime now)
        {
            ShowCounter();
            if (history.Version == shownVersion) return;
            if (list.Items.Count > 0 && Math.Abs((now - lastShown).TotalSeconds) < RefreshSeconds) return;
            Show();
        }

        void ShowCounter()
        {
            count.Content = L.T(counter.Active ? "StopCounting" : "StartCounting");
            count.IsEnabled = counter.Active || settings.ConnectionHistory;
            countNote.Text = L.T(counter.Active ? "CountingOn" : "CountingOff");
        }

        public void Show()
        {
            ShowCounter();
            shownVersion = history.Version;
            lastShown = DateTime.Now;
            List<ConnectionRecord> found = history.Find(search.Text.Trim());
            list.Items.Clear();
            for (int i = 0; i < found.Count && i < Shown; i++) list.Items.Add(Row(found[i]));
            status.Text = found.Count == 0 ? L.T("HistoryEmpty")
                : found.Count > Shown ? L.F("HistoryShown", Shown, found.Count)
                : L.F("ConnectionCount", found.Count);
            clear.IsEnabled = history.Count > 0;
        }

        static HistoryRow Row(ConnectionRecord r)
        {
            IPAddress address;
            string where = !r.Incoming && IPAddress.TryParse(r.Address, out address)
                ? new IPEndPoint(address, r.Port).ToString()
                : r.Address;
            string time = r.FirstSeen.ToString("dd.MM  HH:mm", CultureInfo.InvariantCulture) + " – " +
                          r.LastSeen.ToString("HH:mm", CultureInfo.InvariantCulture);
            string guess = r.DirectionGuessed ? "Guess" : "";
            string detail = r.Incoming
                ? L.T("DirectionIncoming" + guess) + " · " + L.F("LocalPort", r.Port)
                : L.T("DirectionOutgoing" + guess);
            if (r.BytesSent > 0 || r.BytesReceived > 0)
                detail += " · " + BlockContactText.Bytes(r.BytesSent, r.BytesReceived);
            string from = r.Domain.Length > 0 ? r.Domain : r.Path;
            if (from.Length > 0) detail += " · " + from;
            return new HistoryRow(r.Program, where, time, detail);
        }
    }
}
