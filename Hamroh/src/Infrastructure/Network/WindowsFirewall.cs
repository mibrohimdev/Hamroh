using System;
using System.Collections.Generic;
using System.Globalization;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>
    /// Windows Firewall through its COM interface. Reading works for every user; adding and
    /// removing rules needs administrator rights.
    /// </summary>
    public sealed class WindowsFirewall : IFirewall
    {
        /// <summary>The group of the app's rules in the Windows Firewall console.</summary>
        public const string Group = "Hamroh";

        const int AnyProtocol = 256, Inbound = 1, Outbound = 2, ActionBlock = 0, AllProfiles = 0x7FFFFFFF;
        // Domain, private and public
        static readonly int[] Profiles = { 1, 2, 4 };

        static dynamic Create(string progId)
        {
            return Activator.CreateInstance(Type.GetTypeFromProgID(progId, true));
        }

        const string DescriptionStart = "Added by Hamroh on ", DateFormat = "yyyy-MM-dd HH:mm";

        public List<string> RuleNames()
        {
            return new List<string>(Rules().Keys);
        }

        /// <summary>The blocks with the dates they were added.</summary>
        public List<Block> Blocks()
        {
            var rules = Rules();
            var blocks = Block.FromRuleNames(rules.Keys);
            foreach (var block in blocks)
                foreach (var direction in new[] { BlockDirection.In, BlockDirection.Out })
                {
                    string description;
                    if (!rules.TryGetValue(block.RuleName(direction), out description)) continue;
                    DateTime added = AddedAt(description);
                    if (added > block.Added) block.Added = added;
                }
            return blocks;
        }

        /// <summary>DateTime.MinValue if the description was changed or is missing.</summary>
        public static DateTime AddedAt(string description)
        {
            DateTime added;
            return description != null && description.StartsWith(DescriptionStart, StringComparison.Ordinal) &&
                   DateTime.TryParseExact(description.Substring(DescriptionStart.Length), DateFormat,
                       CultureInfo.InvariantCulture, DateTimeStyles.None, out added)
                ? added
                : DateTime.MinValue;
        }

        /// <summary>The app's own rules: name and description.</summary>
        Dictionary<string, string> Rules()
        {
            var found = new Dictionary<string, string>();
            dynamic policy = Create("HNetCfg.FwPolicy2");
            foreach (dynamic rule in policy.Rules)
            {
                string name = rule.Name as string;
                // Both marks must match, so another program's rule is never taken for ours
                if (name != null && name.StartsWith(Block.RulePrefix, StringComparison.Ordinal) &&
                    (rule.Grouping as string) == Group)
                    found[name] = rule.Description as string;
            }
            return found;
        }

        /// <summary>False if the firewall is off for a network profile that is in use.</summary>
        public static bool Enabled
        {
            get
            {
                dynamic policy = Create("HNetCfg.FwPolicy2");
                int current = policy.CurrentProfileTypes;
                foreach (int profile in Profiles)
                    if ((current & profile) != 0 && !(bool)policy.FirewallEnabled[profile]) return false;
                return true;
            }
        }

        /// <summary>The rule as an object that is not in the firewall yet.</summary>
        public static object CreateRule(Block block, BlockDirection direction)
        {
            dynamic rule = Create("HNetCfg.FWRule");
            rule.Name = block.RuleName(direction);
            rule.Description = DescriptionStart + DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture);
            rule.Grouping = Group;
            rule.Protocol = AnyProtocol;
            if (block.Program) rule.ApplicationName = block.Target;
            else rule.RemoteAddresses = block.Target;
            rule.Direction = direction == BlockDirection.In ? Inbound : Outbound;
            rule.Action = ActionBlock;
            rule.Profiles = AllProfiles;
            rule.Enabled = true;
            return rule;
        }

        public void Add(Block block, BlockDirection direction)
        {
            dynamic policy = Create("HNetCfg.FwPolicy2");
            dynamic rule = CreateRule(block, direction);
            policy.Rules.Add(rule);
        }

        public void Remove(string ruleName)
        {
            dynamic policy = Create("HNetCfg.FwPolicy2");
            policy.Rules.Remove(ruleName);
        }
    }
}
