using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Diagnostics;
using Hamroh.Infrastructure.Network;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>
    /// The connections tab. Windows is read on a background thread, and only while the tab
    /// is on screen.
    /// </summary>
    sealed class ConnectionList : ILocalized
    {
        const int RefreshSeconds = 2;
        const int DnsSeconds = 30;

        readonly ObservableCollection<ConnectionRow> rows = new ObservableCollection<ConnectionRow>();
        readonly ConnectionTracker tracker = new ConnectionTracker();
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        readonly ListBox list;
        readonly TextBox search;
        readonly CheckBox pause;
        readonly TextBlock count;
        readonly Button copy, open;
        readonly ChoiceBox viewBox, directionBox;
        readonly Button blockIp, blockProgram;
        readonly BlockActions actions;
        readonly TrustedPrograms trusted;
        readonly Button trust;
        readonly CheckBox hideTrusted;
        // Outgoing and incoming together unless the user chooses otherwise
        BlockDirection direction = BlockDirection.Both;

        // Used only by the background thread, one read at a time
        Dictionary<IPAddress, string> names = new Dictionary<IPAddress, string>();
        List<TrackedConnection> current = new List<TrackedConnection>();
        Dictionary<int, ProgramInfo> programs = new Dictionary<int, ProgramInfo>();
        ConnectionView view = ConnectionView.Internet;
        DateTime lastRead = DateTime.MinValue, lastDns = DateTime.MinValue;
        bool reading, loaded;

        public ConnectionList(FrameworkElement root, BlockActions actions, TrustedPrograms trusted)
        {
            this.actions = actions;
            this.trusted = trusted;
            trust = (Button)root.FindName("TrustButton");
            hideTrusted = (CheckBox)root.FindName("HideTrustedCheck");
            hideTrusted.Checked += delegate { Show(); };
            hideTrusted.Unchecked += delegate { Show(); };
            trust.Click += delegate
            {
                var row = Selected;
                if (row == null || row.Path.Length == 0) return;
                trusted.Toggle(row.Path);
                Show();
            };
            blockIp = (Button)root.FindName("BlockIpButton");
            blockProgram = (Button)root.FindName("BlockProgramButton");
            var directions = new[] { BlockDirection.Both, BlockDirection.Out, BlockDirection.In };
            directionBox = new ChoiceBox((ComboBox)root.FindName("BlockDirectionBox"),
                () => Array.ConvertAll(directions, d => L.T("Direction" + d)),
                () => Array.IndexOf(directions, direction),
                index => direction = directions[index]);
            blockIp.Click += delegate { BlockSelected(false); };
            blockProgram.Click += delegate { BlockSelected(true); };
            actions.Changed += EnableButtons;
            list = (ListBox)root.FindName("ConnectionRows");
            search = (TextBox)root.FindName("ConnectionSearch");
            pause = (CheckBox)root.FindName("PauseCheck");
            count = (TextBlock)root.FindName("ConnectionCount");
            copy = (Button)root.FindName("CopyIpButton");
            open = (Button)root.FindName("OpenFileButton");
            list.ItemsSource = rows;

            viewBox = new ChoiceBox((ComboBox)root.FindName("ViewBox"),
                () => new[] { L.T("ViewInternet"), L.T("ViewLocal"), L.T("ViewOpenPorts"), L.T("ViewAll") },
                () => (int)view,
                index =>
                {
                    view = (ConnectionView)index;
                    Show();
                });
            search.TextChanged += delegate { Show(); };
            list.SelectionChanged += delegate { EnableButtons(); };
            copy.Click += delegate { CopyAddress(); };
            open.Click += delegate { OpenFolder(); };
            EnableButtons();
        }

        public void ApplyLanguage()
        {
            viewBox.Refresh();
            directionBox.Refresh();
            Show();
        }

        /// <summary>Called every second while the tab is on screen.</summary>
        public void Refresh(DateTime now)
        {
            if (reading || (pause.IsChecked == true && loaded)) return;
            if (Math.Abs((now - lastRead).TotalSeconds) < RefreshSeconds) return;
            lastRead = now;
            bool readDns = Math.Abs((now - lastDns).TotalSeconds) >= DnsSeconds;
            if (readDns) lastDns = now;

            reading = true;
            ThreadPool.QueueUserWorkItem(delegate
            {
                NetworkSnapshot snapshot = null;
                try { snapshot = NetworkSnapshot.Read(readDns); }
                // An unhandled error on this thread would end the app
                catch (Exception ex) { ErrorLog.Write(ex); }
                dispatcher.BeginInvoke(new Action(() => Apply(snapshot)));
            });
        }

        void Apply(NetworkSnapshot snapshot)
        {
            reading = false;
            if (snapshot == null) return;
            // Names are kept after they leave the cache: the connection outlives the record
            if (snapshot.Names != null)
                foreach (var pair in snapshot.Names) names[pair.Key] = pair.Value;
            programs = snapshot.Programs;
            current = tracker.Update(snapshot.Connections, DateTime.Now);
            loaded = true;
            Show();
        }

        /// <summary>Brings the rows in line with the latest snapshot and the filters.</summary>
        void Show()
        {
            if (!loaded)
            {
                count.Text = L.T("ConnectionsLoading");
                return;
            }

            string text = search.Text.Trim();
            var wanted = new List<ConnectionRow>();
            var existing = new Dictionary<string, ConnectionRow>();
            foreach (var row in rows) existing[row.Key] = row;

            foreach (var item in current)
            {
                var c = item.Connection;
                if (!ConnectionViews.Includes(view, c)) continue;

                ProgramInfo program;
                programs.TryGetValue(c.ProcessId, out program);
                string name = string.IsNullOrEmpty(program.Name) ? "PID " + c.ProcessId : program.Name;
                bool isTrusted = trusted.Contains(program.Path);
                if (isTrusted && hideTrusted.IsChecked == true) continue;
                string address = c.IsOpenPort ? EndPoint(c.LocalAddress, c.LocalPort) : EndPoint(c.RemoteAddress, c.RemotePort);
                string domain = null;
                if (c.RemoteAddress != null) names.TryGetValue(c.RemoteAddress, out domain);
                if (text.Length > 0 && !Contains(name, text) && !Contains(address, text) && !Contains(domain, text))
                    continue;

                ConnectionRow found;
                if (!existing.TryGetValue(item.Connection.Key, out found)) found = new ConnectionRow(item.Connection.Key);
                found.Connection = c;
                found.Path = program.Path ?? "";
                found.Set(name, address, StateText(c), Detail(item, domain, found.Path),
                    (isTrusted ? "✓ " + L.T("TrustedMark") + " · " : "") + L.F("FirstSeen", item.FirstSeen.ToString("HH:mm:ss", CultureInfo.InvariantCulture)) +
                    " · PID " + c.ProcessId);
                wanted.Add(found);
            }

            Sync(wanted);
            count.Text = L.F("ConnectionCount", rows.Count);
            EnableButtons();
        }

        /// <summary>Removes the rows that are gone and inserts the new ones in sorted order.</summary>
        void Sync(List<ConnectionRow> wanted)
        {
            var keep = new HashSet<ConnectionRow>(wanted);
            for (int i = rows.Count - 1; i >= 0; i--)
                if (!keep.Contains(rows[i])) rows.RemoveAt(i);

            var present = new HashSet<ConnectionRow>(rows);
            foreach (var row in wanted)
            {
                if (present.Contains(row)) continue;
                int at = 0;
                while (at < rows.Count && Compare(rows[at], row) <= 0) at++;
                rows.Insert(at, row);
            }
        }

        static int Compare(ConnectionRow a, ConnectionRow b)
        {
            int byName = string.Compare(a.Program, b.Program, StringComparison.CurrentCultureIgnoreCase);
            return byName != 0 ? byName : string.CompareOrdinal(a.Address, b.Address);
        }

        static string Detail(TrackedConnection item, string domain, string path)
        {
            string protocol = item.Connection.Udp ? "UDP" : "TCP";
            string guess = item.DirectionGuessed ? "Guess" : "";
            string direction =
                item.Direction == ConnectionDirection.Incoming ? " · " + L.T("DirectionIncoming" + guess) :
                item.Direction == ConnectionDirection.Outgoing ? " · " + L.T("DirectionOutgoing" + guess) : "";
            string where = !string.IsNullOrEmpty(domain) ? domain : path;
            return protocol + direction + (string.IsNullOrEmpty(where) ? "" : " · " + where);
        }

        static string StateText(Connection c)
        {
            if (c.Udp) return L.T("StateUdp");
            switch (c.State)
            {
                case ConnectionState.Listening: return L.T("StateListening");
                case ConnectionState.Established: return L.T("StateEstablished");
                case ConnectionState.SynSent:
                case ConnectionState.SynReceived: return L.T("StateConnecting");
                default: return L.T("StateClosing");
            }
        }

        static string EndPoint(IPAddress address, int port)
        {
            // IPv6 addresses contain colons, so they are bracketed before the port
            return new IPEndPoint(address, port).ToString();
        }

        static bool Contains(string value, string part)
        {
            return value != null && value.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        ConnectionRow Selected { get { return list.SelectedItem as ConnectionRow; } }

        void EnableButtons()
        {
            var row = Selected;
            copy.IsEnabled = row != null;
            open.IsEnabled = row != null && row.Path.Length > 0;
            trust.IsEnabled = row != null && row.Path.Length > 0;
            trust.Content = L.T(row != null && trusted.Contains(row.Path) ? "Untrust" : "Trust");
            blockIp.IsEnabled = !actions.Busy && row != null && row.Connection.RemoteAddress != null;
            blockProgram.IsEnabled = !actions.Busy && row != null && row.Path.Length > 0;
        }

        void BlockSelected(bool program)
        {
            var row = Selected;
            if (row == null) return;
            // Copied now: the row can change while the confirmation is open
            string target = program ? row.Path
                : row.Connection.RemoteAddress == null ? null : row.Connection.RemoteAddress.ToString();
            if (!string.IsNullOrEmpty(target))
                actions.Block(new Block { Program = program, Target = target, Direction = direction });
        }

        /// <summary>Copies the remote address, or the local one for an open port.</summary>
        void CopyAddress()
        {
            var row = Selected;
            if (row == null) return;
            var c = row.Connection;
            try { Clipboard.SetText((c.RemoteAddress ?? c.LocalAddress).ToString()); }
            // Another program may be holding the clipboard
            catch (COMException ex) { ErrorLog.Write(ex); }
        }

        void OpenFolder()
        {
            var row = Selected;
            if (row == null || !File.Exists(row.Path)) return;
            try
            {
                // Shows the file selected in its folder; the program itself is not started
                using (Process.Start("explorer.exe", "/select,\"" + row.Path + "\"")) { }
            }
            catch (Win32Exception ex) { ErrorLog.Write(ex); }
        }
    }
}
