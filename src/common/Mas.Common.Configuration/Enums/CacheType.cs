namespace Mas.Common.Configuration.Enums
{
    /// <summary>
    /// Specifies the available cache expiration strategies.
    /// </summary>
    public enum CacheType
    {
        /// <summary>
        /// Uses the default cache expiration policy.
        /// </summary>
        Default,

        /// <summary>
        /// The cache entry expires at a fixed point in time.
        /// </summary>
        AbsoluteExpiration,

        /// <summary>
        /// The cache entry expires after a specified duration from the time it was created.
        /// </summary>
        AbsoluteExpirationRelativeToNow,

        /// <summary>
        /// The cache entry expires if it is not accessed within a specified time interval.
        /// </summary>
        SlidingExpiration
    }
}
