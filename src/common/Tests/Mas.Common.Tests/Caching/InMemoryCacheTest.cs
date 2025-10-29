using Mas.Common.Configuration.Enums;
using Mas.Common.Configuration.Impl;
using Mas.Common.Configuration.Interface;
using Mas.Common.Core.Caching;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using System.Globalization;
using System.Reflection;

namespace Mas.Common.Tests.Caching
{
    public class InMemoryCacheTest
    {
        private readonly Mock<IMemoryCache> _mockMemoryCache;
        private readonly Mock<ICacheEntry> _mockCacheEntry;
        object cacheKeyName = "testKey";
        object cacheKeyValue = "testValue";
        private InMemoryCache cache;

        public InMemoryCacheTest()
        {
            _mockCacheEntry = new Mock<ICacheEntry>();
            _mockMemoryCache = new Mock<IMemoryCache>();
        }

        [Fact]
        public void InMemory_Cache_Should_ReturnNull_When_KeyNotFound()
        {
            object outValue = null;
            _mockMemoryCache.Setup(m => m.TryGetValue(It.IsAny<object>(), out outValue!))
                .Returns(false);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            var res = cache.GetCache<object>((string)cacheKeyName);
            Assert.Null(res);

            _mockMemoryCache.Verify(m => m.TryGetValue(It.IsAny<object>(), out outValue!), Times.Once);
        }

        [Fact]
        public void InMemory_Cache_Should_GetValue()
        {
            _mockMemoryCache.Setup(m => m.CreateEntry(It.IsAny<object>()))
                .Callback((object k) => cacheKeyName = (string)k).Returns(_mockCacheEntry.Object);

            _mockCacheEntry.SetupSet(m => m.Value = It.IsAny<object>()).Callback<object>(v => cacheKeyValue = (string)v);

            _mockMemoryCache.Setup(m => m.TryGetValue(It.IsAny<object>(), out cacheKeyValue!))
                .Returns(true);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            var res = cache.GetCache<object>((string)cacheKeyName);
            _mockMemoryCache.Verify(x => x.TryGetValue(It.IsAny<object>(), out cacheKeyValue!), Times.Once);
            Assert.Equal(cacheKeyValue, res);

            _mockMemoryCache.VerifyNoOtherCalls();
            _mockCacheEntry.VerifyNoOtherCalls();
        }

        [Fact]
        public void InMemory_Cache_Should_SaveCache_WithDefaultSettings()
        {
            _mockMemoryCache.Setup(m => m.CreateEntry(It.IsAny<object>()))
                .Callback((object k) => cacheKeyName = (string)k).Returns(_mockCacheEntry.Object);

            _mockCacheEntry.SetupSet(m => m.Value = It.IsAny<object>()).Callback<object>(v => cacheKeyValue = (string)v);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            cache.SetCache((string)cacheKeyName, cacheKeyValue, new CacheSettings
            {
                CacheType = CacheType.Default,
                Value = "1"
            });
            _mockMemoryCache.Verify(x => x.CreateEntry(It.IsAny<object>()), Times.Once);
            _mockCacheEntry.VerifySet(x => x.Value = It.IsAny<object>(), Times.Once);
        }

        [Fact]
        public void InMemory_Cache_Should_SaveCache_WithSettings()
        {
            _mockMemoryCache.Setup(m => m.CreateEntry(It.IsAny<object>()))
                .Callback((object k) => cacheKeyName = (string)k).Returns(_mockCacheEntry.Object);

            _mockCacheEntry.SetupSet(m => m.Value = It.IsAny<object>()).Callback<object>(v => cacheKeyValue = (string)v);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            cache.SetCache((string)cacheKeyName, cacheKeyValue, new CacheSettings
            {
                CacheType = CacheType.SlidingExpiration,
                Value = "1"
            });
            _mockMemoryCache.Verify(x => x.CreateEntry(It.IsAny<object>()), Times.Once);
            _mockCacheEntry.VerifySet(x => x.Value = It.IsAny<object>(), Times.Once);
        }

        [Fact]
        public void InMemory_Cache_Should_SaveCache_WithAbsoluteExpirationSettings()
        {
            _mockMemoryCache.Setup(m => m.CreateEntry(It.IsAny<object>()))
                .Callback((object k) => cacheKeyName = (string)k).Returns(_mockCacheEntry.Object);

            _mockCacheEntry.SetupSet(m => m.Value = It.IsAny<object>()).Callback<object>(v => cacheKeyValue = (string)v);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            cache.SetCache((string)cacheKeyName, cacheKeyValue, new CacheSettings
            {
                CacheType = CacheType.AbsoluteExpiration,
                Value = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture)
            });
            _mockMemoryCache.Verify(x => x.CreateEntry(It.IsAny<object>()), Times.Once);
            _mockCacheEntry.VerifySet(x => x.Value = It.IsAny<object>(), Times.Once);
        }

        [Fact]
        public void InMemory_Cache_Should_SaveCache()
        {
            _mockMemoryCache.Setup(m => m.CreateEntry(It.IsAny<object>()))
                .Callback((object k) => cacheKeyName = (string)k).Returns(_mockCacheEntry.Object);

            _mockCacheEntry.SetupSet(m => m.Value = It.IsAny<object>()).Callback<object>(v => cacheKeyValue = (string)v);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            cache.SetCache((string)cacheKeyName, cacheKeyValue);
            _mockMemoryCache.Verify(x => x.CreateEntry(It.IsAny<object>()), Times.Once);
            _mockCacheEntry.VerifySet(x => x.Value = It.IsAny<object>(), Times.Once);
        }

        [Fact]
        public void InMemory_Cache_Should_SaveCache_WithMemorySettings()
        {
            _mockMemoryCache.Setup(m => m.CreateEntry(It.IsAny<object>()))
                .Callback((object k) => cacheKeyName = (string)k).Returns(_mockCacheEntry.Object);

            _mockCacheEntry.SetupSet(m => m.Value = It.IsAny<object>()).Callback<object>(v => cacheKeyValue = (string)v);

            cache = new InMemoryCache(_mockMemoryCache.Object);
            cache.Set((string)cacheKeyName, cacheKeyValue, new MemoryCacheEntryOptions());
            _mockMemoryCache.Verify(x => x.CreateEntry(It.IsAny<object>()), Times.Once);
            _mockCacheEntry.VerifySet(x => x.Value = It.IsAny<object>(), Times.Once);
        }

        [Fact]
        public void InMemory_Cache_Should_ThrowException_While_SaveCache()
        {
            cache = new InMemoryCache(_mockMemoryCache.Object);
            Assert.Throws<ArgumentNullException>(() => cache.SetCache((string)cacheKeyName, cacheKeyValue, null));
            _mockMemoryCache.VerifyNoOtherCalls();
            _mockCacheEntry.VerifyNoOtherCalls();
        }

        [Fact]
        public void GetCacheOptions_ReturnsDefault_WhenCacheSettingsIsNullOrValueIsNullOrEmpty()
        {
            // Arrange
            ICacheSettings? nullSettings = null;
            var emptyValueSettings = new CacheSettings { CacheType = CacheType.AbsoluteExpirationRelativeToNow, Value = "" };
            var nullValueSettings = new CacheSettings { CacheType = CacheType.AbsoluteExpirationRelativeToNow, Value = null };

            // Act
#pragma warning disable CS8602, CS8601 // Dereference of a possibly null reference.
            var resultNull = typeof(InMemoryCache).GetMethod("GetCacheOptions", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { nullSettings }) as MemoryCacheEntryOptions;
            var resultEmpty = typeof(InMemoryCache).GetMethod("GetCacheOptions", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { emptyValueSettings }) as MemoryCacheEntryOptions;

            var resultNullValue = typeof(InMemoryCache).GetMethod("GetCacheOptions", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { nullValueSettings }) as MemoryCacheEntryOptions;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            // Assert
            Assert.NotNull(resultNull);
            Assert.Equal(TimeSpan.FromMinutes(120), resultNull.AbsoluteExpirationRelativeToNow);

            Assert.NotNull(resultEmpty);
            Assert.Equal(TimeSpan.FromMinutes(120), resultEmpty.AbsoluteExpirationRelativeToNow);

            Assert.NotNull(resultNullValue);
            Assert.Equal(TimeSpan.FromMinutes(120), resultNullValue.AbsoluteExpirationRelativeToNow);

            _mockMemoryCache.VerifyNoOtherCalls();
            _mockCacheEntry.VerifyNoOtherCalls();
        }
    }
}
