namespace Mas.Common.Configuration.Interface
{
    /// <summary>
    /// Specifies the contract for a vault settings.
    /// </summary>
    public interface IVaultSettings
    {
        /// <summary>
        /// Gets or Sets the Vault address.
        /// </summary>
        string? VaultAddress { get; set; }
        /// <summary>
        /// Gets or Sets the Delimiter.
        /// </summary>
        string? Delimiter { get; set; }
        /// <summary>
        /// Gets or Sets the KeyVault Identifier Prefix.
        /// </summary>
        string? KeyVaultIdentifierPrefix { get; set; }

        string? ClientId { get; set; }
    }
}
