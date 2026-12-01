using System.Collections.Generic;

namespace Hamroh.Core.Network
{
    /// <summary>The app's own blocking rules in a firewall. Adding and removing needs administrator rights.</summary>
    public interface IFirewall
    {
        /// <summary>The names of the rules the app created.</summary>
        List<string> RuleNames();
        /// <param name="direction">One direction: In or Out.</param>
        void Add(Block block, BlockDirection direction);
        void Remove(string ruleName);
    }
}
