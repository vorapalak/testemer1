using Microsoft.Extensions.DependencyInjection;

namespace Mas.Fx.Core.Tests
{
    public class ServiceLocatorTests
    {
        private class TestService { }
        private class AnotherService { }


        [Fact]
        public void Get_ReturnsService_WhenRegistered()
        {
            var services = new ServiceCollection();
            services.AddSingleton<TestService>();
            var provider = services.BuildServiceProvider();

            ServiceLocator.SetProvider(provider);
            var service = ServiceLocator.Get<TestService>();

            Assert.NotNull(service);
        }

        [Fact]
        public void Get_ReturnsNull_WhenNotRegistered()
        {
            var services = new ServiceCollection();
            var provider = services.BuildServiceProvider();

            ServiceLocator.SetProvider(provider);
            Assert.Throws<InvalidOperationException>(() => ServiceLocator.Get<TestService>());
        }

        [Fact]
        public void Get_Throws_WhenProviderNotSet()
        {
            ServiceLocator.SetProvider(null!);
            Assert.Throws<ArgumentNullException>(() =>
                ServiceLocator.Get<TestService>()
            );
        }

        [Fact]
        public void GetRequiredKeyedService_ReturnsService_WhenRegistered()
        {
            var services = new ServiceCollection();
            services.AddKeyedSingleton<TestService>("key1");
            var provider = services.BuildServiceProvider();

            ServiceLocator.SetProvider(provider);
            var service = ServiceLocator.Get<TestService>("key1");

            Assert.NotNull(service);
        }

        [Fact]
        public void GetRequiredKeyedService_Throws_WhenNotRegistered()
        {
            var services = new ServiceCollection();
            var provider = services.BuildServiceProvider();

            ServiceLocator.SetProvider(provider);
            Assert.Throws<InvalidOperationException>(() =>
                ServiceLocator.Get<TestService>("key1")
            );
        }

        [Fact]
        public void GetRequiredKeyedService_Throws_WhenProviderNotSet()
        {
            ServiceLocator.SetProvider(null!);
            Assert.Throws<ArgumentNullException>(() =>
                ServiceLocator.Get<TestService>("key1")
            );
        }
    }
}
