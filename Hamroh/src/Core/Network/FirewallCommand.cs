namespace Hamroh.Core.Network
{
    /// <summary>
    /// What the elevated helper is asked to do. These are all the commands there are:
    /// <c>block ip|program in|out|both TARGET</c>, <c>unblock ip|program TARGET</c> and
    /// <c>unblock-all</c>.
    /// </summary>
    public sealed class FirewallCommand
    {
        public enum Action { Block, Unblock, UnblockAll }

        public Action Verb;
        /// <summary>Null for UnblockAll.</summary>
        public Block Block;

        public static bool TryParse(string[] args, out FirewallCommand command)
        {
            command = null;
            if (args == null || args.Length == 0) return false;
            if (args[0] == "unblock-all" && args.Length == 1)
            {
                command = new FirewallCommand { Verb = Action.UnblockAll };
                return true;
            }

            bool block = args[0] == "block";
            if (!(block && args.Length == 4) && !(args[0] == "unblock" && args.Length == 3)) return false;
            if (args[1] != "ip" && args[1] != "program") return false;

            var direction = BlockDirection.Both;
            if (block)
            {
                if (args[2] == "in") direction = BlockDirection.In;
                else if (args[2] == "out") direction = BlockDirection.Out;
                else if (args[2] != "both") return false;
            }
            string target = args[args.Length - 1];
            if (target.Length == 0) return false;

            command = new FirewallCommand
            {
                Verb = block ? Action.Block : Action.Unblock,
                Block = new Block { Program = args[1] == "program", Target = target, Direction = direction }
            };
            return true;
        }

        /// <summary>
        /// The command line of this command. The target is quoted; targets that passed
        /// BlockPolicy or come from a rule name contain no quotes and don't end in a backslash.
        /// </summary>
        public string ToArguments()
        {
            if (Verb == Action.UnblockAll) return "unblock-all";
            string kind = Block.Program ? "program" : "ip";
            string target = "\"" + Block.Target.Replace("\"", "") + "\"";
            if (Verb == Action.Unblock) return "unblock " + kind + " " + target;
            string direction = Block.Direction == BlockDirection.Both ? "both"
                : Block.Direction == BlockDirection.In ? "in" : "out";
            return "block " + kind + " " + direction + " " + target;
        }

        /// <summary>
        /// Carries the command out. Only rules the app created are ever removed.
        /// </summary>
        public BlockRefusal Run(IFirewall firewall, BlockPolicy policy)
        {
            if (Verb == Action.Block)
            {
                string target;
                var refusal = Block.Program
                    ? policy.CheckProgram(Block.Target, out target)
                    : policy.CheckAddress(Block.Target, out target);
                if (refusal != BlockRefusal.None) return refusal;

                var block = new Block { Program = Block.Program, Target = target, Direction = Block.Direction };
                // Blocking again replaces the earlier choice of directions
                Remove(firewall, block);
                if ((block.Direction & BlockDirection.In) != 0) firewall.Add(block, BlockDirection.In);
                if ((block.Direction & BlockDirection.Out) != 0) firewall.Add(block, BlockDirection.Out);
                return BlockRefusal.None;
            }

            // Unblocking needs no policy: it can only remove the app's own rules
            Remove(firewall, Verb == Action.UnblockAll ? null : Block);
            return BlockRefusal.None;
        }

        /// <param name="only">The target whose rules are removed; null removes all of them.</param>
        static void Remove(IFirewall firewall, Block only)
        {
            foreach (var name in firewall.RuleNames())
            {
                Block found;
                if (!Block.TryParse(name, out found)) continue;
                if (only == null || (found.Program == only.Program &&
                    string.Equals(found.Target, only.Target, System.StringComparison.OrdinalIgnoreCase)))
                    firewall.Remove(name);
            }
        }
    }
}
