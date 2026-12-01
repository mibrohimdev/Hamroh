using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Threading;
using Hamroh.Core.Configuration;
using Hamroh.Core.Network;
using Hamroh.Core.Notifications;
using Hamroh.Infrastructure.Diagnostics;
using Hamroh.Infrastructure.Network;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;

namespace Hamroh.App
{
    /// <summary>
    /// Watches connections in the background for the history and the new-program alert. It
    /// reads nothing while both are off. A connection shorter than the interval can be missed.
    /// </summary>
    public sealed class ConnectionMonitor
    {
        const int IntervalSeconds = 5;
        const int DnsSeconds = 60;
        const int SaveSeconds = 60;
        const int ListedPrograms = 3;

        readonly Settings settings;
        readonly INotifier notifier;
        readonly ConnectionHistory history;
        readonly TrustedPrograms trusted;
        readonly KnownPrograms known = new KnownPrograms();
        readonly string historyPath, programsPath;
        readonly ConnectionTracker tracker = new ConnectionTracker();
        readonly Dictionary<IPAddress, string> names = new Dictionary<IPAddress, string>();
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;

        DateTime lastRead = DateTime.MinValue, lastDns = DateTime.MinValue, lastSave = DateTime.MinValue;
        int savedVersion;
        bool reading;

        public ConnectionMonitor(Settings settings, INotifier notifier, ConnectionHistory history,
            string historyPath, string programsPath, TrustedPrograms trusted = null)
        {
            this.settings = settings;
            this.notifier = notifier;
            this.history = history;
            this.trusted = trusted ?? new TrustedPrograms();
            this.historyPath = historyPath;
            this.programsPath = programsPath;
            ConnectionHistoryFile.Load(historyPath, history);
            savedVersion = history.Version;
            // Old days are dropped even if the history has been turned off since
            history.Prune(DateTime.Now, settings.HistoryDays);
            KnownProgramsFile.Load(programsPath, known);
        }

        /// <summary>Called every second.</summary>
        public void Tick(DateTime now)
        {
            // Also saves what was removed on the connections page
            if (Math.Abs((now - lastSave).TotalSeconds) >= SaveSeconds)
            {
                history.Prune(now, settings.HistoryDays);
                Save();
                lastSave = now;
            }

            if (!settings.ConnectionHistory && !settings.NewProgramAlerts) return;
            if (reading || Math.Abs((now - lastRead).TotalSeconds) < IntervalSeconds) return;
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
                dispatcher.BeginInvoke(new Action(() =>
                {
                    reading = false;
                    if (snapshot != null) Apply(snapshot, DateTime.Now);
                }));
            });
        }

        public void Apply(NetworkSnapshot snapshot, DateTime now)
        {
            if (snapshot.Names != null)
                foreach (var pair in snapshot.Names) names[pair.Key] = pair.Value;

            var connected = new List<string>();
            foreach (var item in tracker.Update(snapshot.Connections, now))
            {
                var c = item.Connection;
                // Only the internet: local traffic is neither remembered nor reported
                if (!ConnectionViews.Includes(ConnectionView.Internet, c)) continue;
                ProgramInfo program;
                snapshot.Programs.TryGetValue(c.ProcessId, out program);
                connected.Add(program.Path);
                if (settings.ConnectionHistory) history.Add(Record(item, program, now));
            }

            // Nothing is learned while the alerts are off. Only the very first look is silent: after
            // turning them on again, programs that appeared in the meantime are reported
            if (!settings.NewProgramAlerts) return;
            var added = known.Observe(connected);
            added.RemoveAll(trusted.Contains);
            Announce(added);
            KnownProgramsFile.Save(programsPath, known);
        }

        ConnectionRecord Record(TrackedConnection item, ProgramInfo program, DateTime now)
        {
            var c = item.Connection;
            bool incoming = item.Direction == ConnectionDirection.Incoming;
            string domain;
            names.TryGetValue(c.RemoteAddress, out domain);
            return new ConnectionRecord
            {
                FirstSeen = now,
                LastSeen = now,
                Program = string.IsNullOrEmpty(program.Name) ? "PID " + c.ProcessId : program.Name,
                Path = program.Path ?? "",
                Address = c.RemoteAddress.ToString(),
                // The other side of an incoming connection uses a new port every time
                Port = incoming ? c.LocalPort : c.RemotePort,
                Incoming = incoming,
                DirectionGuessed = item.DirectionGuessed,
                Domain = domain ?? ""
            };
        }

        /// <summary>Several new programs share one notification.</summary>
        void Announce(List<string> added)
        {
            if (added.Count == 0) return;
            var lines = new List<string>();
            for (int i = 0; i < added.Count && i < ListedPrograms; i++)
                lines.Add(Path.GetFileName(added[i]));
            string body = string.Join(", ", lines);
            if (added.Count > ListedPrograms) body += " " + L.F("AndMore", added.Count - ListedPrograms);
            notifier.Show(new Notification(L.T("NewProgramTitle"), body, settings.Sound));
        }

        public void Save()
        {
            if (history.Version != savedVersion)
            {
                int version = history.Version;
                if (ConnectionHistoryFile.Save(historyPath, history)) savedVersion = version;
            }
            KnownProgramsFile.Save(programsPath, known);
        }
    }
}
