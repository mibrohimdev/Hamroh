using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Diagnostics;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>
    /// Runs Hamroh.Traffic.exe with administrator rights and receives its byte counts through
    /// a pipe. The app only reads from the pipe. The helper ends when the pipe is closed.
    /// </summary>
    public sealed class TrafficCounter
    {
        public const string FileName = "Hamroh.Traffic.exe";

        /// <summary>One per start, so that a stopped run can't affect the next one.</summary>
        sealed class Run
        {
            public volatile bool Stopped;
        }

        public readonly ByteCounts Counts = new ByteCounts();
        volatile Run current;

        /// <summary>True from Start until the helper is gone.</summary>
        public bool Active { get { return current != null; } }

        /// <summary>Windows asks for permission. Nothing happens if the helper is missing.</summary>
        public void Start()
        {
            string file = Path.Combine(FirewallHelper.AppFolder, FileName);
            if (current != null || !File.Exists(file)) return;
            var run = current = new Run();
            new Thread(() => Receive(run, file)) { IsBackground = true }.Start();
        }

        public void Stop()
        {
            var run = current;
            if (run != null) run.Stopped = true;
            current = null;
        }

        void Receive(Run run, string file)
        {
            try
            {
                string name = "Hamroh.Traffic." + Guid.NewGuid().ToString("N");
                using (var pipe = new NamedPipeServerStream(name, PipeDirection.In, 1,
                    PipeTransmissionMode.Byte, PipeOptions.Asynchronous))
                {
                    var connected = pipe.BeginWaitForConnection(null, null);
                    var start = new ProcessStartInfo(file, name)
                    {
                        UseShellExecute = true,
                        Verb = "runas",
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                    using (var helper = Process.Start(start))
                    {
                        while (!connected.AsyncWaitHandle.WaitOne(500))
                            if (run.Stopped || helper.HasExited) return;
                    }
                    pipe.EndWaitForConnection(connected);
                    using (var reader = new StreamReader(pipe))
                    {
                        // The helper writes at least once a second, so a stop is noticed soon
                        string line;
                        while (!run.Stopped && (line = reader.ReadLine()) != null) Counts.Add(line);
                    }
                }
            }
            // The user said no to the permission prompt, or Windows could not start the helper
            catch (Win32Exception ex) { ErrorLog.Write(ex); }
            catch (IOException ex) { ErrorLog.Write(ex); }
            catch (InvalidOperationException ex) { ErrorLog.Write(ex); }
            catch (UnauthorizedAccessException ex) { ErrorLog.Write(ex); }
            finally
            {
                if (current == run) current = null;
            }
        }
    }
}
