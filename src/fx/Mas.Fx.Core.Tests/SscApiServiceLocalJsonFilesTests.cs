using Mas.Fx.Core.Models;
using Mas.Fx.Core.Services;

namespace Mas.Fx.Core.Tests
{
    public class SscApiServiceLocalJsonFilesTests
    {
        [Fact]
        public async Task InitWorkstation_SimpleTestAsync()
        {
            var service = new SscApiServiceLocalJsonFiles();
            var foo = await service.InitWorkstation(1, 1);
            Assert.Single(((MasSscWorkstation)foo.Value).Resources);
            Assert.Equal("Test RG", ((MasSscWorkstation)foo.Value).ResourceGroupName);
        }

        [Fact]
        public async Task InitResourceFunctions_SimpleTest()
        {
            var service = new SscApiServiceLocalJsonFiles();
            var foo = await service.InitResourceFunctions(null);

            Assert.NotNull(((MasSscInitResourceFunctionsResponse)foo.Value).Functions);
            Assert.Single(((MasSscInitResourceFunctionsResponse)foo.Value).Functions);
            Assert.True(((MasSscInitResourceFunctionsResponse)foo.Value).Functions.First().Default);
        }

        [Fact]
        public async Task InitWorkUnitItems_SimpleTestAsync()
        {
            var service = new SscApiServiceLocalJsonFiles();
            var foo = await service.InitWorkUnitItems(1, 1, 1);

            Assert.Single(((MasSscInitWorkUnitItemsResponse)foo.Value).WorkUnitItems);
            Assert.Equal("12284923", ((MasSscInitWorkUnitItemsResponse)foo.Value).WorkUnitItems.First().SerialNumber);
        }
    }
}
