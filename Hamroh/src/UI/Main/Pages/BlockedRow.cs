using Hamroh.Core.Network;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>One line of the blocked list.</summary>
    public sealed class BlockedRow
    {
        public readonly Block Block;
        public string Target { get { return Block.Target; } }
        public string Kind { get; private set; }

        public BlockedRow(Block block, string kind)
        {
            Block = block;
            Kind = kind;
        }
    }
}
