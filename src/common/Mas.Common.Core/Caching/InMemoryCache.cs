using Mas.Common.Configuration.Enums;
using Mas.Common.Configuration.Impl;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Interface;
using Mas.Common.Guard;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;

namespace Mas.Common.Core.Caching
{
    /// <summary>
    /// Provides an in-memory cache implementation using <see cref="IMemoryCache"/>.
    /// Supports various cache expiration strategies via <see cref="ICacheSettings"/>.
    /// </summary>
    public class InMemoryCache(IMemoryCache memoryCache) : ICache
    {
        private readonly IMemoryCache _memoryCache = memoryCache;
        private const int _defaultCacheTiming = 120;
        private const CacheType _defaultCacheType = CacheType.AbsoluteExpirationRelativeToNow;

        /// <inheritdoc/>
        public T? GetCache<T>(string key)
        {
            return _memoryCache.Get<T>(key);
        }

        /// <summary>
        /// Sets a cache entry with the specified options.
        /// </summary>
        /// <typeparam name="T">The type of the object.</typeparam>
        /// <param name="key">An object identifying the requested entry.</param>
        /// <param name="value">The value of the cache entry.</param>
        /// <param name="memoryCacheEntryOptions">The cache entry options.</param>
        public void Set<T>(string key, T value, MemoryCacheEntryOptions memoryCacheEntryOptions)
        {
            _memoryCache.Set(key, value, memoryCacheEntryOptions);
        }

        /// <inheritdoc/>
        public void SetCache<T>(string key, T value)
        {
            SetCache(key, value, new CacheSettings
            {
                CacheType = _defaultCacheType,
                Value = _defaultCacheTiming.ToString(CultureInfo.InvariantCulture)
            });
        }

        /// <inheritdoc/>
        public void SetCache<T>(string key, T value, ICacheSettings? settings)
        {
            Verify.If.Null(settings);
            _memoryCache.Set(key, value, GetCacheOptions(settings));
        }

        private static MemoryCacheEntryOptions GetCacheOptions(ICacheSettings cacheSettings)
        {
            if (cacheSettings == null || string.IsNullOrEmpty(cacheSettings.Value))
            {
                return new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_defaultCacheTiming)
                };
            }
            switch (cacheSettings.CacheType)
            {
                case CacheType.AbsoluteExpiration:
                    return new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = DateTimeOffset.Parse(cacheSettings.Value, CultureInfo.InvariantCulture)
                    };
                case CacheType.AbsoluteExpirationRelativeToNow:
                    return new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(Convert.ToDouble(cacheSettings.Value, CultureInfo.InvariantCulture))
                    };
                case CacheType.SlidingExpiration:
                    return new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromMinutes(Convert.ToDouble(cacheSettings.Value, CultureInfo.InvariantCulture))
                    };
                default:
                    return new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_defaultCacheTiming)
                    };
            }
        }
    }
}
