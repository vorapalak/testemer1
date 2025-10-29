using Mas.Common.Tests.Database.MySql;
using MySqlConnector;

namespace Mas.Common.Tests.Database.Command
{
    /// <summary>
    /// <see cref="MySqlDbCommandFixture"/>  class in not in use due to UT execution failures on Azure pipeline
    /// </summary>
    [CLSCompliant(false)]
    public class MySqlDbCommandFixture : IDisposable
    {
        public MySqlConnection Connection { get; }
        private bool _disposedValue;

        public MySqlDbCommandFixture()
        {
            var connStr = new MySqlConnectionTests().ConnectionString;
            Connection = new MySqlConnection(connStr);
            Connection.Open();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    Connection?.Dispose();
                }
                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
