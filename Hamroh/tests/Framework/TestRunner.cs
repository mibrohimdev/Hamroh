using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;

namespace Hamroh.Tests
{
    [AttributeUsage(AttributeTargets.Method)]
    sealed class TestAttribute : Attribute { }

    sealed class AssertException : Exception
    {
        public AssertException(string message) : base(message) { }
    }

    static class Assert
    {
        public static void True(bool condition, string message)
        {
            if (!condition) throw new AssertException(message);
        }

        public static void Equal<T>(T expected, T actual, string message = "")
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new AssertException(message + " kutilgan: " + expected + ", chiqdi: " + actual);
        }
    }

    /// <summary>A separate temporary folder per test: real settings are not touched.</summary>
    sealed class TempFolder : IDisposable
    {
        readonly string path = Path.Combine(Path.GetTempPath(), "HamrohTests-" + Guid.NewGuid().ToString("N"));
        public TempFolder() { Directory.CreateDirectory(path); }
        public string File(string name) { return Path.Combine(path, name); }
        public void Dispose() { Directory.Delete(path, true); }
    }

    public static class TestRunner
    {
        /// <summary>Finds and runs all static methods marked with [Test].</summary>
        [STAThread]
        public static int Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            int passed = 0, failed = 0;
            // Some tests cause errors on purpose; they must not reach the user's log
            using (var logs = new TempFolder())
            {
            Hamroh.Infrastructure.Diagnostics.ErrorLog.Folder = logs.File("");
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
            {
                foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (method.GetCustomAttributes(typeof(TestAttribute), false).Length == 0) continue;
                    try
                    {
                        method.Invoke(null, null);
                        passed++;
                        Console.WriteLine("  OK    " + type.Name + "." + method.Name);
                    }
                    catch (TargetInvocationException ex)
                    {
                        failed++;
                        Console.WriteLine("  XATO  " + type.Name + "." + method.Name + ": " + ex.InnerException.Message);
                    }
                }
            }
            }
            Console.WriteLine();
            Console.WriteLine("O'tdi: " + passed + ", xato: " + failed);
            return failed == 0 && passed > 0 ? 0 : 1;
        }
    }
}
