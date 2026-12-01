using System;
using System.Collections.Generic;
using System.Net;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Network;

namespace Hamroh.Tests
{
    /// <summary>
    /// Nothing here changes the computer's firewall: commands run against a fake one.
    /// </summary>
    static class FirewallTests
    {
        sealed class FakeFirewall : IFirewall
        {
            public readonly List<string> Rules = new List<string> { "Another program's rule" };
            public List<string> RuleNames() { return new List<string>(Rules); }
            public void Add(Block block, BlockDirection direction) { Rules.Add(block.RuleName(direction)); }
            public void Remove(string ruleName) { Rules.Remove(ruleName); }
        }

        static BlockPolicy Policy()
        {
            return new BlockPolicy(
                new[] { IPAddress.Parse("192.168.1.5") },
                new[] { IPAddress.Parse("192.168.1.1"), IPAddress.Parse("8.8.8.8") },
                @"C:\Windows", @"C:\Apps\Hamroh");
        }

        static void Address(string text, BlockRefusal expected)
        {
            string target;
            Assert.Equal(expected, Policy().CheckAddress(text, out target), text);
        }

        static void Program(string path, BlockRefusal expected)
        {
            string target;
            Assert.Equal(expected, Policy().CheckProgram(path, out target), path);
        }

        [Test]
        static void ImportantAddressesCannotBeBlocked()
        {
            Address("93.184.216.34", BlockRefusal.None);
            Address("192.168.1.77", BlockRefusal.None);
            Address("2001:db8::5", BlockRefusal.None);
            foreach (var bad in new[] { null, "", "abc", "1", "10.1", "1.2.3.4,5.6.7.8", "1.2.3.0/24", "*" })
                Address(bad, BlockRefusal.Invalid);
            foreach (var own in new[] { "127.0.0.1", "::1", "0.0.0.0", "0.1.2.3", "224.0.0.251",
                     "255.255.255.255", "ff02::1", "192.168.1.5", "::ffff:192.168.1.5" })
                Address(own, BlockRefusal.OwnOrSpecialAddress);
            Address("192.168.1.1", BlockRefusal.NetworkService);
            Address("::ffff:8.8.8.8", BlockRefusal.NetworkService);

            string target;
            Policy().CheckAddress("::ffff:93.184.216.34", out target);
            Assert.Equal("93.184.216.34", target);
        }

        [Test]
        static void SystemAndOwnProgramsCannotBeBlocked()
        {
            Program(@"C:\Apps\Game\game.exe", BlockRefusal.None);
            Program(@"C:\WindowsApps\x.exe", BlockRefusal.None);
            Program(@"C:\Windows\System32\svchost.exe", BlockRefusal.SystemProgram);
            Program(@"C:\Apps\..\windows\explorer.exe", BlockRefusal.SystemProgram);
            Program(@"C:\Apps\Hamroh\Hamroh.exe", BlockRefusal.OwnProgram);
            Program(@"C:\Apps\Hamroh\Hamroh.Firewall.exe", BlockRefusal.OwnProgram);
            foreach (var bad in new[] { null, "", "game.exe", @"\\server\share\a.exe", @"C:\a.dll",
                     @"C:\a*.exe", "C:\\a\".exe", @"C:\a.exe:stream.exe" })
                Program(bad, BlockRefusal.Invalid);
        }

        static BlockRefusal Run(FakeFirewall firewall, params string[] args)
        {
            FirewallCommand command;
            Assert.True(FirewallCommand.TryParse(args, out command), string.Join(" ", args));
            return command.Run(firewall, Policy());
        }

        [Test]
        static void OnlyTheKnownCommandsAreAccepted()
        {
            FirewallCommand command;
            foreach (var bad in new[]
            {
                new string[0], new[] { "block" }, new[] { "delete", "ip", "1.2.3.4" },
                new[] { "block", "ip", "1.2.3.4" }, new[] { "block", "port", "out", "80" },
                new[] { "block", "ip", "up", "1.2.3.4" }, new[] { "unblock", "ip", "" },
                new[] { "unblock-all", "x" }, new[] { "block", "ip", "out", "1.2.3.4", "extra" }
            })
                Assert.True(!FirewallCommand.TryParse(bad, out command), string.Join(" ", bad));
            Assert.Equal("block program both \"C:\\My Apps\\a.exe\"", new FirewallCommand
            {
                Verb = FirewallCommand.Action.Block,
                Block = new Block { Program = true, Target = @"C:\My Apps\a.exe", Direction = BlockDirection.Both }
            }.ToArguments());
        }

        [Test]
        static void CommandsOnlyTouchTheAppsOwnRules()
        {
            var firewall = new FakeFirewall();
            Assert.Equal(BlockRefusal.None, Run(firewall, "block", "ip", "both", "93.184.216.34"));
            Assert.Equal(BlockRefusal.None, Run(firewall, "block", "program", "out", @"C:\Apps\Game\game.exe"));
            Assert.Equal(4, firewall.Rules.Count);
            Assert.Equal(BlockRefusal.NetworkService, Run(firewall, "block", "ip", "both", "192.168.1.1"));
            Assert.Equal(4, firewall.Rules.Count);

            var blocks = Block.FromRuleNames(firewall.RuleNames());
            Assert.Equal(2, blocks.Count);
            Assert.Equal(BlockDirection.Both, blocks[0].Direction);
            Assert.Equal(@"C:\Apps\Game\game.exe", blocks[1].Target);
            Assert.True(blocks[1].Program, "dastur");

            // Blocking again replaces the directions instead of adding rules
            Run(firewall, "block", "ip", "out", "93.184.216.34");
            Assert.Equal(3, firewall.Rules.Count);

            Run(firewall, "unblock", "ip", "93.184.216.34");
            Assert.Equal(2, firewall.Rules.Count);
            Run(firewall, "unblock-all");
            Assert.Equal("Another program's rule", string.Join(";", firewall.Rules));
        }

        static ConnectionRecord Seen(string path, string address, bool incoming, int hour, int minute)
        {
            var time = new DateTime(2026, 12, 1, hour, minute, 30);
            return new ConnectionRecord
            {
                FirstSeen = time, LastSeen = time, Program = System.IO.Path.GetFileName(path), Path = path,
                Address = address, Port = 443, Incoming = incoming
            };
        }

        [Test]
        static void ABlockFindsItsConnectionsInTheHistory()
        {
            var records = new[]
            {
                Seen(@"C:\Apps\a.exe", "93.184.216.34", false, 11, 0),
                Seen(@"C:\Apps\a.exe", "93.184.216.34", false, 12, 9),
                Seen(@"C:\Apps\b.exe", "93.184.216.34", true, 12, 15),
                Seen(@"C:\Apps\a.exe", "1.1.1.1", false, 12, 20)
            };
            var ip = new Block { Target = "93.184.216.34", Direction = BlockDirection.Both };
            var found = BlockContact.Find(ip, records);
            Assert.Equal(2, found.Count);
            Assert.Equal("b.exe", found[0].Program);
            Assert.Equal(new DateTime(2026, 12, 1, 11, 0, 30), found[1].FirstSeen);
            Assert.Equal("443", string.Join(",", found[1].Ports));

            // The minute the block was added in doesn't count as "after"
            var added = new DateTime(2026, 12, 1, 12, 9, 0);
            Assert.True(found[0].SeenAfter(added), "later");
            Assert.True(!found[1].SeenAfter(added), "same minute");
            Assert.True(!found[0].SeenAfter(DateTime.MinValue), "unknown date");

            ip.Direction = BlockDirection.Out;
            Assert.Equal(1, BlockContact.Find(ip, records).Count);

            var program = new Block { Program = true, Target = @"c:\apps\A.EXE", Direction = BlockDirection.Both };
            var own = BlockContact.Find(program, records);
            Assert.Equal(1, own.Count);
            Assert.Equal(2, own[0].Addresses.Count);
        }

        /// <summary>
        /// Fills a real rule object without adding it, which needs no administrator rights,
        /// and reads the existing rules.
        /// </summary>
        [Test]
        static void WindowsAcceptsTheRuleAndCanBeRead()
        {
            var block = new Block { Target = "93.184.216.34", Direction = BlockDirection.Out };
            dynamic rule = WindowsFirewall.CreateRule(block, BlockDirection.Out);
            Assert.Equal(block.RuleName(BlockDirection.Out), (string)rule.Name);
            Assert.Equal(WindowsFirewall.Group, (string)rule.Grouping);
            Assert.True(((string)rule.RemoteAddresses).StartsWith("93.184.216.34"), "manzil");
            Assert.Equal(2, (int)rule.Direction);
            Assert.Equal(0, (int)rule.Action);

            dynamic program = WindowsFirewall.CreateRule(
                new Block { Program = true, Target = @"C:\Apps\a.exe" }, BlockDirection.In);
            Assert.Equal(@"C:\Apps\a.exe", (string)program.ApplicationName);
            Assert.Equal(1, (int)program.Direction);

            var names = new WindowsFirewall().RuleNames();
            Console.WriteLine("        Hamroh qoidalari: " + names.Count + " ta, firewall yoqilgan: " + WindowsFirewall.Enabled);
        }

        [Test]
        static void LocalNetworkPolicyProtectsThisComputer()
        {
            string target;
            var policy = LocalNetwork.Policy(@"C:\Apps\Hamroh");
            Assert.Equal(BlockRefusal.OwnOrSpecialAddress, policy.CheckAddress("127.0.0.1", out target));
        }
    }
}
