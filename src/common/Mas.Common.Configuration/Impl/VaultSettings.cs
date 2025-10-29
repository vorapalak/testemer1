using Mas.Common.Configuration.Interface;

namespace Mas.Common.Configuration.Impl
{
    /// <summary>
    /// Specifies the vault settings class.
    /// </summary>
    public class VaultSettings : IVaultSettings
    {
        /// <inheritdoc/>
        public string? VaultAddress { get; set; }
        /// <inheritdoc/>
        public string? Delimiter { get; set; }
        /// <inheritdoc/>
        public string? KeyVaultIdentifierPrefix { get; set; }

        public string? ClientId { get; set; }
    }
}
