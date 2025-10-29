namespace Mas.Common.Configuration.Interface
{
    /// <summary>
    /// Specifies the contract for a Databsae configuration.
    /// </summary>
    public interface IDbConfiguration
    {
        /// <summary>
        /// Gets or Sets the Host name and address.
        /// </summary>
        string? Host { get; set; }
        /// <summary>
        /// Gets or Sets the User name.
        /// </summary>
        string? UserName { get; set; }
        /// <summary>
        /// Gets or Sets the Secret value.
        /// </summary>
        string? Secret { get; set; }
        /// <summary>
        /// Gets or Sets the Database name and address.
        /// </summary>
        string? DatabaseName { get; set; }
        /// <summary>
        /// Gets or Sets the Collection name. Applicable for MongoDb settings
        /// </summary>
        string? CollectionName { get; set; }
        /// <summary>
        /// Gets or Sets the list of Collection names. Applicable for MongoDb settings
        /// </summary>
        string[]? CollectionNames { get; set; }
        /// <summary>
        /// Gets or Sets the Database connectionstring.
        /// </summary>
        string? ConnectionString { get; set; }
        /// <summary>
        /// Get Sets the list of exception numbers to be handled for retry logic.
        /// </summary>
        int[]? HandleExceptionNumbers { get; set; }
        /// <summary>
        /// Gets or Sets the retry count for database operations.
        /// </summary>
        int? RetryCount { get; set; }
    }
}
