using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Database.Client
{
    [CLSCompliant(false)]
    public class MariaDbClientConnection : IDbClientConnection, IDisposable
    {
        private readonly MySqlConnection _connection;
        private bool _disposed = false;

        public MariaDbClientConnection(IDbClientFactory clientFactory)
        {
            Verify.If.Null(clientFactory, nameof(clientFactory), "Client factory cannot be empty.");
            _connection = (MySqlConnection)clientFactory.CreateConnection();
        }

        public virtual IDbConnection GetConnection => _connection ?? throw new InvalidOperationException("MySQL not connected.");

        public virtual void OpenConnection()
        {
            if (_connection != null)
            {
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
            }
            else
            {
                throw new ArgumentException(nameof(_connection));
            }
        }

        public virtual async Task OpenConnectionAsync()
        {
            if (_connection != null)
            {
                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }
            }
            else
            {
                throw new ArgumentException(nameof(_connection));
            }
        }

        public virtual void CloseConnection()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        public virtual async Task CloseConnectionAsync()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                await _connection.CloseAsync();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _connection?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
