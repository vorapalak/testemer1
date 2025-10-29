using Mas.Common.Configuration.Interface;

namespace Mas.Common.Configuration.Impl
{
    /// <summary>
    /// Specifies the Database configuration class.
    /// </summary>
    public class DbConfiguration : IDbConfiguration
    {
        /// <inheritdoc/>
        public string? Host { get; set; }
        /// <inheritdoc/>
        public string? UserName { get; set; }
        /// <inheritdoc/>
        public string? Secret { get; set; }
        /// <inheritdoc/>
        public string? DatabaseName { get; set; }
        /// <inheritdoc/>
        public string? CollectionName { get; set; }
        /// <inheritdoc/>
        public string[]? CollectionNames { get; set; }
        /// <inheritdoc/>
        public string? ConnectionString { get; set; }
        public int[]? HandleExceptionNumbers { get; set; }
        public int? RetryCount { get; set; }
    }
}
