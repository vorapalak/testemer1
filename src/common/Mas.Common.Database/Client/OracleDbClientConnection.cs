using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Mas.Common.Database.Client
{
    public class OracleDbClientConnection : IDbClientConnection, IDisposable
    {
        private readonly OracleConnection _connection;
        private bool _disposed;

        public OracleDbClientConnection(IDbClientFactory clientFactory)
        {
            Verify.If.Null(clientFactory, nameof(clientFactory), "Client factory cannot be empty.");
            _connection = (OracleConnection)clientFactory.CreateConnection();
        }

        public virtual IDbConnection GetConnection => _connection ?? throw new InvalidOperationException("Oracle DB not connected.");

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
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _connection?.DisposeAsync();
                }
                _disposed = true;
            }
        }
    }
}
