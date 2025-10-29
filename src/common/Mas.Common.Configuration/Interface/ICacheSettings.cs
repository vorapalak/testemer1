using Mas.Common.Configuration.Enums;

namespace Mas.Common.Configuration.Interface
{
    /// <summary>
    /// Specifies the contract for a cache settings.
    /// </summary>
    public interface ICacheSettings
    {
        /// <summary>
        /// Configuration value should be of type CacheType
        /// </summary>
        CacheType CacheType { get; set; }

        /// <summary>
        /// Configuration value for the Cache Type
        /// </summary>
        string? Value { get; set; }
    }
}
