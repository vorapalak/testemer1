using Mas.Common.Core.Provider;
using Microsoft.Extensions.DependencyInjection;

namespace Mas.Common.Tests.Provider
{
    public class CommonServiceProviderTests
    {
        private class TestService { }
        private class AnotherService { }

        [Fact]
        public void GetRequiredService_ReturnsService_WhenRegistered()
        {
            var services = new ServiceCollection();
            services.AddSingleton<TestService>();
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            var service = CommonServiceProvider.GetRequiredService<TestService>();

            Assert.NotNull(service);
        }

        [Fact]
        public void GetRequiredService_Throws_WhenNotRegistered()
        {
            var services = new ServiceCollection();
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            Assert.Throws<InvalidOperationException>(() =>
                CommonServiceProvider.GetRequiredService<TestService>()
            );
        }

        [Fact]
        public void GetRequiredService_Throws_WhenProviderNotSet()
        {
            // Unset provider
            CommonServiceProvider.SetProvider(null!);
            Assert.Throws<ArgumentNullException>(() =>
                CommonServiceProvider.GetRequiredService<TestService>()
            );
        }

        [Fact]
        public void GetService_ReturnsService_WhenRegistered()
        {
            var services = new ServiceCollection();
            services.AddSingleton<TestService>();
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            var service = CommonServiceProvider.GetService<TestService>();

            Assert.NotNull(service);
        }

        [Fact]
        public void GetService_ReturnsNull_WhenNotRegistered()
        {
            var services = new ServiceCollection();
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            var service = CommonServiceProvider.GetService<TestService>();

            Assert.Null(service);
        }

        [Fact]
        public void GetService_Throws_WhenProviderNotSet()
        {
            CommonServiceProvider.SetProvider(null!);
            Assert.Throws<ArgumentNullException>(() =>
                CommonServiceProvider.GetService<TestService>()
            );
        }

        [Fact]
        public void GetRequiredKeyedService_ReturnsService_WhenRegistered()
        {
            var services = new ServiceCollection();
            services.AddKeyedSingleton<TestService>("key1");
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            var service = CommonServiceProvider.GetRequiredKeyedService<TestService>("key1");

            Assert.NotNull(service);
        }

        [Fact]
        public void GetRequiredKeyedService_Throws_WhenNotRegistered()
        {
            var services = new ServiceCollection();
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            Assert.Throws<InvalidOperationException>(() =>
                CommonServiceProvider.GetRequiredKeyedService<TestService>("key1")
            );
        }

        [Fact]
        public void GetRequiredKeyedService_Throws_WhenProviderNotSet()
        {
            CommonServiceProvider.SetProvider(null!);
            Assert.Throws<ArgumentNullException>(() =>
                CommonServiceProvider.GetRequiredKeyedService<TestService>("key1")
            );
        }

        [Fact]
        public void GetKeyedService_ReturnsService_WhenRegistered()
        {
            var services = new ServiceCollection();
            services.AddKeyedSingleton<TestService>("key1");
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            var service = CommonServiceProvider.GetKeyedService<TestService>("key1");

            Assert.NotNull(service);
        }

        [Fact]
        public void GetKeyedService_ReturnsNull_WhenNotRegistered()
        {
            var services = new ServiceCollection();
            var provider = services.BuildServiceProvider();

            CommonServiceProvider.SetProvider(provider);
            var service = CommonServiceProvider.GetKeyedService<TestService>("key1");

            Assert.Null(service);
        }

        [Fact]
        public void GetKeyedService_Throws_WhenProviderNotSet()
        {
            CommonServiceProvider.SetProvider(null!);
            Assert.Throws<ArgumentNullException>(() =>
                CommonServiceProvider.GetKeyedService<TestService>("key1")
            );
        }
    }
}
