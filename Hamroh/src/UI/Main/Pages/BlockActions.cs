using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Diagnostics;
using Hamroh.Infrastructure.Network;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>
    /// Blocking and unblocking as the user sees it: the checks, the confirmation, the
    /// elevated helper and its result. One command runs at a time.
    /// </summary>
    sealed class BlockActions
    {
        readonly FrameworkElement owner;
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;

        /// <summary>A command started or ended, so buttons and lists need an update.</summary>
        public event Action Changed;
        public bool Busy { get; private set; }

        public BlockActions(FrameworkElement owner)
        {
            this.owner = owner;
        }

        public void Block(Block block)
        {
            if (Busy) return;
            // The helper checks again; checking here gives a clear answer without a prompt
            string target;
            var policy = LocalNetwork.Policy(FirewallHelper.AppFolder);
            var refusal = block.Program
                ? policy.CheckProgram(block.Target, out target)
                : policy.CheckAddress(block.Target, out target);
            if (refusal != BlockRefusal.None)
            {
                Tell(L.T("Refusal" + refusal), MessageBoxImage.Warning);
                return;
            }

            block.Target = target;
            string question = L.F(block.Program ? "ConfirmBlockProgram" : "ConfirmBlockIp", target);
            if (!block.Program && IpScopes.Of(System.Net.IPAddress.Parse(target)) == IpScope.LocalNetwork)
                question += "\n\n" + L.T("ConfirmLocalAddress");
            if (Ask(question)) Run(new FirewallCommand { Verb = FirewallCommand.Action.Block, Block = block });
        }

        public void Unblock(Block block)
        {
            if (!Busy) Run(new FirewallCommand { Verb = FirewallCommand.Action.Unblock, Block = block });
        }

        public void UnblockAll()
        {
            if (!Busy && Ask(L.T("ConfirmUnblockAll")))
                Run(new FirewallCommand { Verb = FirewallCommand.Action.UnblockAll });
        }

        void Run(FirewallCommand command)
        {
            Busy = true;
            Raise();
            ThreadPool.QueueUserWorkItem(delegate
            {
                var result = HelperResult.Failed;
                try { result = FirewallHelper.Run(command); }
                // An unhandled error on this thread would end the app
                catch (Exception ex) { ErrorLog.Write(ex); }
                dispatcher.BeginInvoke(new Action(() => Finished(result)));
            });
        }

        void Finished(HelperResult result)
        {
            Busy = false;
            Raise();
            // A cancelled prompt is the user's own choice and needs no message
            if (result == HelperResult.Missing) Tell(L.T("HelperMissing"), MessageBoxImage.Warning);
            if (result == HelperResult.Failed) Tell(L.T("HelperFailed"), MessageBoxImage.Warning);
        }

        void Raise()
        {
            if (Changed != null) Changed();
        }

        bool Ask(string text)
        {
            return MessageBox.Show(Window.GetWindow(owner), text, "Hamroh", MessageBoxButton.YesNo,
                MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }

        void Tell(string text, MessageBoxImage image)
        {
            MessageBox.Show(Window.GetWindow(owner), text, "Hamroh", MessageBoxButton.OK, image);
        }
    }
}
