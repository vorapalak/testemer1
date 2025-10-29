using Mas.Common.DllWrap.Interfaces;
using Mas.Xmtr.Ft1600.NicDaq;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Mas.Xmtr.Ft1600.Tests
{
    public class NicDaqInternalTests
    {
        private readonly Mock<INIcWrapper> _mockNicWrapper;
        public NicDaqInternalTests() 
        {
            _mockNicWrapper = new Mock<INIcWrapper>();
        }

        [Fact]
        public void NicDaq_ConnectHartCh_Throws_On_Null_Request()
        {
            var sut = new NicDaq1600(_mockNicWrapper.Object);
            Assert.Throws<ArgumentNullException>(() => sut.ConnectHartCh(null!));
        }

        [Fact]
        public void NicDaq_ConnectModbusCh_Throws_On_Null_Request()
        {
            var sut = new NicDaq1600(_mockNicWrapper.Object);
            Assert.Throws<ArgumentNullException>(() => sut.ConnectModbusCh(null!));
        }

        [Fact]
        public void NicDaq_NIcConfigure_Throws_On_Null_Request()
        {
            var sut = new NicDaq1600(_mockNicWrapper.Object);
            Assert.Throws<ArgumentNullException>(() => sut.NIcConfigure(null!));
        }

        [Fact]
        public void ServiceExtensions_Register_Singleton_Scoped_Transient()
        {
            var services = new ServiceCollection();

            // Singleton
            services.AddNIcDaqSingleton();
            var providerSingleton = services.BuildServiceProvider();
            var s1a = providerSingleton.GetRequiredService<INIcDaq1600>();
            var s1b = providerSingleton.GetRequiredService<INIcDaq1600>();
            Assert.Same(s1a, s1b);

            // Scoped
            services = new ServiceCollection();
            services.AddNIcDaqScoped();
            var providerScoped = services.BuildServiceProvider();
            using (var scope1 = providerScoped.CreateScope())
            using (var scope2 = providerScoped.CreateScope())
            {
                var c1 = scope1.ServiceProvider.GetRequiredService<INIcDaq1600>();
                var c2 = scope1.ServiceProvider.GetRequiredService<INIcDaq1600>();
                var c3 = scope2.ServiceProvider.GetRequiredService<INIcDaq1600>();
                Assert.Same(c1, c2);
                Assert.NotSame(c1, c3);
            }

            // Transient
            services = new ServiceCollection();
            services.AddNIcDaqTransient();
            var providerTransient = services.BuildServiceProvider();
            var t1 = providerTransient.GetRequiredService<INIcDaq1600>();
            var t2 = providerTransient.GetRequiredService<INIcDaq1600>();
            Assert.NotSame(t1, t2);
        }
    }
}
