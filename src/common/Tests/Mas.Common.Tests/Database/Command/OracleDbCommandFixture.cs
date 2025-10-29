using Oracle.ManagedDataAccess.Client;

namespace Mas.Common.Tests.Database.Command
{
    public class OracleDbCommandFixture : IDisposable
    {
        public OracleConnection Connection { get; }
        private bool _disposedValue;

        public OracleDbCommandFixture()
        {
            Connection = new OracleConnection();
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
