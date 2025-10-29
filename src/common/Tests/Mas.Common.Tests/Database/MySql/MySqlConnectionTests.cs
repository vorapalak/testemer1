using MySqlConnector;

namespace Mas.Common.Tests.Database.MySql
{
    public class MySqlConnectionTests : IDisposable
    {
        private readonly FakeMySqlServer m_server;
        private readonly MySqlConnectionStringBuilder m_csb;

        public MySqlConnectionTests()
        {
            m_server = new();

            m_server.Start();

            m_csb = new()
            {
                Server = "localhost",
                Port = (uint)m_server.Port,
                ConnectionTimeout = 60u
            };
        }

        public string ConnectionString => m_csb.ConnectionString;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            m_server.Stop();
        }
    }
}
