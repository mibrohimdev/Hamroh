namespace Hamroh.Infrastructure.Network
{
    public enum HelperResult
    {
        Done,
        /// <summary>The user didn't allow administrator rights.</summary>
        Cancelled,
        /// <summary>The helper is not next to the app.</summary>
        Missing,
        /// <summary>The helper refused the target, or the firewall reported an error.</summary>
        Failed
    }
}
