using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Interface;
using Mas.Common.Tests.Database.MySql;
using Moq;
using MySqlConnector;

namespace Mas.Common.Tests.Database.Client
{
    /// <summary>
    /// <see cref="MySqlClientFixture"/>  class in not in use due to UT execution failures on Azure pipeline
    /// </summary>
    public class MySqlClientFixture : IDisposable
    {
        public Mock<IDbConfiguration> MockConfig { get; }
        public Mock<IDbClientFactory> MockDbClientFactory { get; }
        public string ConnectionString { get; }
        private bool _disposed = false;

        public MySqlClientFixture()
        {
            ConnectionString = new MySqlConnectionTests().ConnectionString;
            MockConfig = new Mock<IDbConfiguration>();
            MockDbClientFactory = new Mock<IDbClientFactory>();

            SetupMocks();
        }

        private void SetupMocks()
        {
            MockConfig.SetupGet(c => c.ConnectionString).Returns(ConnectionString);
            MockDbClientFactory.Setup(c => c.CreateConnection()).Returns(() =>
            {
                return new MySqlConnection(ConnectionString);
            });
        }

        public void ResetMocks()
        {
            MockConfig.Reset();
            MockDbClientFactory.Reset();
            SetupMocks();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                // Clean up any resources if needed
                _disposed = true;
            }
        }
    }
}
