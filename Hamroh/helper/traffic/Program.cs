using System;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;
using Hamroh.Infrastructure.Network;

[assembly: AssemblyTitle("Hamroh Traffic Helper")]
[assembly: AssemblyProduct("Hamroh")]
[assembly: AssemblyVersion("2.0.0.0")]

namespace Hamroh.TrafficHelper
{
    /// <summary>
    /// Runs with administrator rights while Hamroh counts bytes. It writes the byte counts of
    /// internet TCP connections to Hamroh's pipe and reads nothing from it. It reads no files,
    /// opens no network connections and exits when the pipe is closed.
    /// </summary>
    static class Program
    {
        static int Main(string[] args)
        {
            if (args.Length != 1 || !Regex.IsMatch(args[0], @"\AHamroh\.Traffic\.[0-9a-f]{32}\z")) return 1;
            try
            {
                // Anonymous: the other end must not be able to act with our rights
                using (var pipe = new NamedPipeClientStream(".", args[0], PipeDirection.Out,
                    PipeOptions.None, TokenImpersonationLevel.Anonymous))
                {
                    pipe.Connect(10000);
                    var writer = new StreamWriter(pipe);
                    var meter = new TcpByteMeter();
                    while (true)
                    {
                        foreach (var line in meter.Read(ConnectionReader.Read())) writer.WriteLine(line);
                        // An empty line shows that the pipe is still open
                        writer.WriteLine();
                        writer.Flush();
                        Thread.Sleep(1000);
                    }
                }
            }
            catch (IOException) { return 0; }
            catch (TimeoutException) { return 2; }
            catch (UnauthorizedAccessException) { return 2; }
        }
    }
}
