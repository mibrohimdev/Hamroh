using System;
using System.Collections.Generic;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// A blocked IP address or program. In the firewall it is one rule per direction, and the
    /// rule's name says what it blocks.
    /// </summary>
    public sealed class Block
    {
        /// <summary>Every firewall rule the app creates starts with this.</summary>
        public const string RulePrefix = "Hamroh block: ";
        const string IpPart = "IP ", ProgramPart = "program ", InPart = " (in)", OutPart = " (out)";

        public bool Program;
        /// <summary>An IP address, or the full path of a program.</summary>
        public string Target;
        public BlockDirection Direction;
        /// <summary>DateTime.MinValue when unknown.</summary>
        public DateTime Added;

        /// <param name="direction">One direction: In or Out.</param>
        public string RuleName(BlockDirection direction)
        {
            return RulePrefix + (Program ? ProgramPart : IpPart) + Target +
                   (direction == BlockDirection.In ? InPart : OutPart);
        }

        /// <summary>Reads a rule name back. False for rules the app did not create.</summary>
        public static bool TryParse(string ruleName, out Block block)
        {
            block = null;
            if (ruleName == null || !ruleName.StartsWith(RulePrefix, StringComparison.Ordinal)) return false;
            string rest = ruleName.Substring(RulePrefix.Length);

            BlockDirection direction;
            if (rest.EndsWith(InPart, StringComparison.Ordinal)) direction = BlockDirection.In;
            else if (rest.EndsWith(OutPart, StringComparison.Ordinal)) direction = BlockDirection.Out;
            else return false;
            rest = rest.Substring(0, rest.Length - (direction == BlockDirection.In ? InPart : OutPart).Length);

            bool program = rest.StartsWith(ProgramPart, StringComparison.Ordinal);
            if (!program && !rest.StartsWith(IpPart, StringComparison.Ordinal)) return false;
            string target = rest.Substring(program ? ProgramPart.Length : IpPart.Length);
            if (target.Length == 0) return false;

            block = new Block { Program = program, Target = target, Direction = direction };
            return true;
        }

        /// <summary>One entry per target, with the directions of all its rules together.</summary>
        public static List<Block> FromRuleNames(IEnumerable<string> names)
        {
            var byTarget = new SortedDictionary<string, Block>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in names)
            {
                Block block, known;
                if (!TryParse(name, out block)) continue;
                string key = (block.Program ? ProgramPart : IpPart) + block.Target;
                if (byTarget.TryGetValue(key, out known)) known.Direction |= block.Direction;
                else byTarget.Add(key, block);
            }
            return new List<Block>(byTarget.Values);
        }
    }
}
