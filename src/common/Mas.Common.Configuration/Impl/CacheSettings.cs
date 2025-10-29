using Mas.Common.Configuration.Enums;
using Mas.Common.Configuration.Interface;

namespace Mas.Common.Configuration.Impl
{
    /// <summary>
    /// Specifies the cache settings class.
    /// </summary>
    public class CacheSettings : ICacheSettings
    {
        /// <inheritdoc/>
        public CacheType CacheType { get; set; }
        /// <inheritdoc/>
        public string? Value { get; set; }
    }
}
