using System;
using System.Collections.Generic;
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
    /// The blocked tab. The list is read from Windows Firewall itself, so it also shows
    /// rules that were removed or added elsewhere.
    /// </summary>
    sealed class BlockedList : ILocalized
    {
        readonly BlockActions actions;
        readonly ConnectionHistory history;
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        readonly ListBox list;
        readonly Button unblock, unblockAll, reload;
        readonly TextBlock status, warning;

        List<Block> blocks;
        bool firewallOn = true, failed, reading, readAgain;

        public BlockedList(FrameworkElement root, BlockActions actions, ConnectionHistory history)
        {
            this.actions = actions;
            this.history = history;
            list = (ListBox)root.FindName("BlockedRows");
            unblock = (Button)root.FindName("UnblockButton");
            unblockAll = (Button)root.FindName("UnblockAllButton");
            reload = (Button)root.FindName("ReloadBlockedButton");
            status = (TextBlock)root.FindName("BlockedStatus");
            warning = (TextBlock)root.FindName("FirewallWarning");

            list.SelectionChanged += delegate { EnableButtons(); };
            unblock.Click += delegate
            {
                var row = list.SelectedItem as BlockedRow;
                if (row != null) actions.Unblock(row.Block);
            };
            unblockAll.Click += delegate { actions.UnblockAll(); };
            reload.Click += delegate { Reload(); };
            actions.Changed += () =>
            {
                EnableButtons();
                if (!actions.Busy) Reload();
            };
            EnableButtons();
        }

        public void ApplyLanguage()
        {
            Show();
        }

        /// <summary>Reads the firewall on a background thread.</summary>
        public void Reload()
        {
            if (reading)
            {
                readAgain = true;
                return;
            }
            reading = true;
            ThreadPool.QueueUserWorkItem(delegate
            {
                List<Block> found = null;
                bool on = true;
                try
                {
                    found = new WindowsFirewall().Blocks();
                    on = WindowsFirewall.Enabled;
                }
                // For example, the firewall service is off or managed by other software
                catch (Exception ex) { ErrorLog.Write(ex); }
                dispatcher.BeginInvoke(new Action(() => Apply(found, on)));
            });
        }

        void Apply(List<Block> found, bool on)
        {
            reading = false;
            failed = found == null;
            if (found != null) blocks = found;
            firewallOn = on;
            Show();
            if (!readAgain) return;
            readAgain = false;
            Reload();
        }

        void Show()
        {
            var selected = list.SelectedItem as BlockedRow;
            list.Items.Clear();
            var records = history.Find(null);
            if (blocks != null)
                foreach (var block in blocks)
                {
                    var row = new BlockedRow(block,
                        L.T(block.Program ? "KindProgram" : "KindIp") + " · " + L.T("Direction" + block.Direction) +
                        (block.Added == DateTime.MinValue ? ""
                            : " · " + L.F("BlockedOn", ReminderText.DayAndTime(block.Added))),
                        BlockContactText.Describe(block, BlockContact.Find(block, records)));
                    list.Items.Add(row);
                    if (selected != null && selected.Target == row.Target) list.SelectedItem = row;
                }
            status.Text = failed ? L.T("BlockedUnreadable")
                : blocks == null ? L.T("ConnectionsLoading")
                : blocks.Count == 0 ? L.T("BlockedEmpty")
                : L.F("ConnectionCount", blocks.Count);
            warning.Text = L.T("FirewallOff");
            warning.Visibility = firewallOn ? Visibility.Collapsed : Visibility.Visible;
            EnableButtons();
        }

        void EnableButtons()
        {
            unblock.IsEnabled = !actions.Busy && list.SelectedItem != null;
            unblockAll.IsEnabled = !actions.Busy && blocks != null && blocks.Count > 0;
            reload.IsEnabled = !actions.Busy;
        }
    }
}
