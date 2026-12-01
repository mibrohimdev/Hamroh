using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>Names and file paths of running processes.</summary>
    public static class ProgramReader
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(uint access, bool inherit, int processId);
        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr handle);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern bool QueryFullProcessImageName(IntPtr process, int flags, StringBuilder name, ref int size);

        // Enough for the path, and granted for most processes without administrator rights
        const uint QueryLimitedInformation = 0x1000;

        public static Dictionary<int, ProgramInfo> Read(IEnumerable<int> processIds)
        {
            var names = new Dictionary<int, string>();
            foreach (var process in Process.GetProcesses())
                using (process) names[process.Id] = process.ProcessName;

            var result = new Dictionary<int, ProgramInfo>();
            foreach (var id in processIds)
            {
                if (result.ContainsKey(id)) continue;
                string name;
                if (!names.TryGetValue(id, out name)) name = "";
                result.Add(id, new ProgramInfo { Name = name, Path = PathOf(id) });
            }
            return result;
        }

        static string PathOf(int processId)
        {
            IntPtr handle = OpenProcess(QueryLimitedInformation, false, processId);
            if (handle == IntPtr.Zero) return "";
            try
            {
                var path = new StringBuilder(1024);
                int size = path.Capacity;
                return QueryFullProcessImageName(handle, 0, path, ref size) ? path.ToString() : "";
            }
            finally
            {
                CloseHandle(handle);
            }
        }
    }
}
