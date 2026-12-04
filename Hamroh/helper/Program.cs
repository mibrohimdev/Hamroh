using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Network;

[assembly: AssemblyTitle("Hamroh Firewall Helper")]
[assembly: AssemblyProduct("Hamroh")]
[assembly: AssemblyVersion("2.0.0.0")]

namespace Hamroh.Helper
{
    /// <summary>
    /// The only part of Hamroh that runs with administrator rights. It runs one command from
    /// FirewallCommand and exits. It reads no files, opens no connections and writes nothing
    /// but its own firewall rules.
    /// </summary>
    static class Program
    {
        // Other exit codes are the numbers of BlockRefusal
        const int Ok = 0, BadCommand = 1, FirewallError = 2;

        static int Main(string[] args)
        {
            FirewallCommand command;
            if (!FirewallCommand.TryParse(args, out command)) return BadCommand;
            try
            {
                string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                return (int)command.Run(new WindowsFirewall(), LocalNetwork.Policy(folder));
            }
            catch (COMException) { return FirewallError; }
            catch (UnauthorizedAccessException) { return FirewallError; }
            catch (ArgumentException) { return FirewallError; }
        }
    }
}
