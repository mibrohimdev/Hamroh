using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Hamroh.App;
using Hamroh.Core.Configuration;
using Hamroh.Core.Network;
using Hamroh.Core.Notifications;
using Hamroh.Infrastructure.Network;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.Tests
{
    static class ConnectionMonitorTests
    {
        static readonly DateTime Noon = new DateTime(2026, 12, 1, 12, 0, 0);

        sealed class Shown : INotifier
        {
            public readonly List<Notification> All = new List<Notification>();
            public void Show(Notification notification) { All.Add(notification); }
        }

        /// <summary>One established connection per pair of process id and remote address.</summary>
        static NetworkSnapshot Snapshot(params object[] pairs)
        {
            var snapshot = new NetworkSnapshot
            {
                Connections = new List<Connection>(),
                Programs = new Dictionary<int, ProgramInfo>()
            };
            for (int i = 0; i < pairs.Length; i += 2)
            {
                int pid = (int)pairs[i];
                snapshot.Connections.Add(new Connection
                {
                    ProcessId = pid, State = ConnectionState.Established,
                    LocalAddress = IPAddress.Parse("192.168.1.5"), LocalPort = 50000 + i,
                    RemoteAddress = IPAddress.Parse((string)pairs[i + 1]), RemotePort = 443
                });
                snapshot.Programs[pid] = new ProgramInfo { Name = "app" + pid, Path = @"C:\Apps\app" + pid + ".exe" };
            }
            return snapshot;
        }

        static ConnectionMonitor Monitor(TempFolder temp, Settings settings, Shown shown, ConnectionHistory history)
        {
            return new ConnectionMonitor(settings, shown, history, temp.File("history.txt"), temp.File("programs.txt"));
        }

        [Test]
        static void NothingIsRememberedWhileTurnedOff()
        {
            using (var temp = new TempFolder())
            {
                var shown = new Shown();
                var history = new ConnectionHistory();
                var monitor = Monitor(temp, new Settings(), shown, history);
                monitor.Apply(Snapshot(1, "93.184.216.34"), Noon);
                monitor.Save();
                Assert.Equal(0, history.Count);
                Assert.Equal(0, shown.All.Count);
                Assert.True(!File.Exists(temp.File("history.txt")) && !File.Exists(temp.File("programs.txt")), "fayl yaratildi");
            }
        }

        [Test]
        static void HistoryMergesSightingsAndSkipsLocalOnes()
        {
            var settings = new Settings { ConnectionHistory = true };
            using (var temp = new TempFolder())
            {
                var history = new ConnectionHistory();
                var monitor = Monitor(temp, settings, new Shown(), history);
                var first = Snapshot(1, "93.184.216.34", 2, "192.168.1.9");
                first.Names = new Dictionary<IPAddress, string> { { IPAddress.Parse("93.184.216.34"), "example.org" } };
                monitor.Apply(first, DateTime.Now.AddMinutes(-1));
                // The same program and address again, from another local port
                monitor.Apply(Snapshot(1, "93.184.216.34"), DateTime.Now);
                Assert.Equal(1, history.Count);
                var record = history.Find(null)[0];
                Assert.True(record.LastSeen > record.FirstSeen, "oxirgi ko'rilgan vaqt");
                Assert.Equal("example.org", record.Domain);
                Assert.Equal(1, history.Find("EXAMPLE").Count);
                Assert.Equal(0, history.Find("boshqa").Count);

                // What was saved is read back
                monitor.Save();
                var loaded = new ConnectionHistory();
                Monitor(temp, settings, new Shown(), loaded);
                Assert.Equal(1, loaded.Count);
                var back = loaded.Find(null)[0];
                Assert.Equal("app1", back.Program);
                Assert.Equal(@"C:\Apps\app1.exe", back.Path);
                Assert.Equal("93.184.216.34", back.Address);
                Assert.Equal(443, back.Port);
                Assert.Equal("example.org", back.Domain);

                // Clearing removes the file
                history.Clear();
                monitor.Save();
                Assert.True(!File.Exists(temp.File("history.txt")), "fayl qoldi");
            }
        }

        [Test]
        static void OnlyNewInternetAddressesAskForTheDnsCache()
        {
            var connections = Snapshot(1, "93.184.216.34", 2, "192.168.1.9").Connections;
            var seen = new HashSet<IPAddress>();
            Assert.True(NetworkSnapshot.HasNewAddress(connections, seen), "new address");
            seen.Add(IPAddress.Parse("93.184.216.34"));
            Assert.True(!NetworkSnapshot.HasNewAddress(connections, seen), "seen or local");
        }

        [Test]
        static void CountedBytesReachTheRecordAndTheFile()
        {
            using (var temp = new TempFolder())
            {
                var counter = new TrafficCounter();
                var history = new ConnectionHistory();
                var monitor = new ConnectionMonitor(new Settings { ConnectionHistory = true }, new Shown(), history,
                    temp.File("history.txt"), temp.File("programs.txt"), null, counter);
                var snapshot = Snapshot(1, "93.184.216.34");
                var c = snapshot.Connections[0];
                Assert.True(counter.Counts.Add(ByteCounts.Line(c, 100, 2000)), "line");
                Assert.True(!counter.Counts.Add("") && !counter.Counts.Add("a|b|c|d|-1|2"), "not a line");
                monitor.Apply(snapshot, DateTime.Now);
                // Reported after the connection has closed
                counter.Counts.Add(ByteCounts.Line(c, 1, 2));
                monitor.Apply(Snapshot(), DateTime.Now);

                monitor.Save();
                var loaded = new ConnectionHistory();
                ConnectionHistoryFile.Load(temp.File("history.txt"), loaded);
                var record = loaded.Find(null)[0];
                Assert.Equal(101L, record.BytesSent);
                Assert.Equal(2002L, record.BytesReceived);
            }
        }

        [Test]
        static void OldDaysAreForgottenAndBrokenLinesSkipped()
        {
            var history = new ConnectionHistory();
            foreach (int age in new[] { 0, 6, 7 })
                history.Add(new ConnectionRecord { FirstSeen = Noon.AddDays(-age), LastSeen = Noon.AddDays(-age), Address = "1.1.1." + age });
            history.Prune(Noon, 7);
            Assert.Equal(2, history.Count);

            using (var temp = new TempFolder())
            {
                File.WriteAllText(temp.File("history.txt"), "buzilgan\na\tb\tc\td\te\tf\tg\th\n");
                var loaded = new ConnectionHistory();
                ConnectionHistoryFile.Load(temp.File("history.txt"), loaded);
                Assert.Equal(0, loaded.Count);
            }
        }

        [Test]
        static void HistoryRemembersWhetherTheDirectionWasGuessed()
        {
            using (var temp = new TempFolder())
            {
                // Files from earlier versions have no mark: all their directions were guesses
                string time = "2026-12-01 12:00:00";
                string old = string.Join("\t", new[] { time, time, "app", "", "1.1.1.1", "443", "out", "" });
                string reported = string.Join("\t", new[] { time, time, "app", "", "1.1.1.2", "8080", "in+", "" });
                File.WriteAllText(temp.File("history.txt"), old + "\n" + reported + "\n");

                var history = new ConnectionHistory();
                ConnectionHistoryFile.Load(temp.File("history.txt"), history);
                var guess = history.Find("1.1.1.1")[0];
                Assert.True(!guess.Incoming && guess.DirectionGuessed, "old line");
                var known = history.Find("1.1.1.2")[0];
                Assert.True(known.Incoming && !known.DirectionGuessed, "reported line");

                // Seeing the same connection again confirms it, even at the same moment
                history.Add(new ConnectionRecord
                {
                    FirstSeen = Noon, LastSeen = Noon, Program = "app", Address = "1.1.1.1", Port = 443
                });
                Assert.True(!guess.DirectionGuessed, "confirmed");
                // A later guess doesn't take that back
                history.Add(new ConnectionRecord
                {
                    FirstSeen = Noon, LastSeen = Noon.AddMinutes(1), Program = "app", Address = "1.1.1.1", Port = 443,
                    DirectionGuessed = true
                });
                Assert.True(!guess.DirectionGuessed, "stays confirmed");

                Assert.True(ConnectionHistoryFile.Save(temp.File("history.txt"), history), "saved");
                var loaded = new ConnectionHistory();
                ConnectionHistoryFile.Load(temp.File("history.txt"), loaded);
                Assert.True(!loaded.Find("1.1.1.1")[0].DirectionGuessed, "mark kept");
                Assert.True(loaded.Find("1.1.1.2")[0].Incoming, "direction kept");
            }
        }

        [Test]
        static void OnlyProgramsAfterTheFirstLookAreAnnounced()
        {
            var settings = new Settings { NewProgramAlerts = true };
            using (var temp = new TempFolder())
            {
                var shown = new Shown();
                var history = new ConnectionHistory();
                var monitor = Monitor(temp, settings, shown, history);
                monitor.Apply(Snapshot(1, "93.184.216.34"), Noon);
                Assert.Equal(0, shown.All.Count);
                monitor.Apply(Snapshot(1, "93.184.216.34", 2, "93.184.216.35"), Noon.AddSeconds(5));
                Assert.Equal(1, shown.All.Count);
                Assert.True(shown.All[0].Body.Contains("app2.exe"), shown.All[0].Body);
                // Alerts alone keep no history
                Assert.Equal(0, history.Count);

                // After a restart the programs are still known
                var again = new Shown();
                Monitor(temp, settings, again, new ConnectionHistory())
                    .Apply(Snapshot(2, "93.184.216.35", 3, "93.184.216.36", 4, "93.184.216.37",
                        5, "93.184.216.38", 6, "93.184.216.39"), Noon.AddMinutes(1));
                Assert.Equal(1, again.All.Count);
                Assert.True(again.All[0].Body.Contains("1"), again.All[0].Body);
            }
        }
    }
}
