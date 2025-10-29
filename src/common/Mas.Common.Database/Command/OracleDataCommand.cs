using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Mas.Common.Database.Command
{
    /// <summary>
    /// Represents an Oracle database command that can be executed asynchronously.
    /// </summary>
    public partial class OracleDataCommand : IDataCommand
    {
        private readonly OracleCommand _command;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDataCommand"/> class with the specified command text and connection.
        /// </summary>
        /// <param name="commandText">The text of the command to execute.</param>
        /// <param name="connection">The database connection to associate with the command.</param>
        public OracleDataCommand(string? commandText, IDbConnection? connection)
        {
            var oracleConnection = Verify.If.Null(connection, nameof(connection), "Connection cannot be empty.");
            _command = new OracleCommand(commandText, (OracleConnection)oracleConnection);
        }

        /// <inheritdoc/>
        public CommandType CommandType { get => _command.CommandType; set => _command.CommandType = value; }

        /// <inheritdoc/>
        public DbParameterCollection Parameters => _command.Parameters;

        /// <inheritdoc/>
        public async Task<DbDataReader> ExecuteReaderAsync(CancellationToken cancellationToken = default) => await _command.ExecuteReaderAsync(cancellationToken);

        /// <inheritdoc/>
        public async Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken = default) => await _command.ExecuteNonQueryAsync(cancellationToken);

        /// <inheritdoc/>
        public async Task<object?> ExecuteScalarAsync(CancellationToken cancellationToken = default) => await _command.ExecuteScalarAsync(cancellationToken);


        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _command.Dispose();
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// To resolve code smell S1200.
    /// </summary>
    public partial class OracleDataCommand
    {
        /// <inheritdoc/>
        public T GetParameterValue<T>(string parameterName)
        {
            var parameter = _command.Parameters[parameterName];
            if (parameter == null || parameter.Value == DBNull.Value || parameter.Value == null)
            {
                return default!;
            }

            object converted = GetParameterValue(parameterName);

            return (T)Convert.ChangeType(converted, typeof(T), CultureInfo.InvariantCulture);
        }

        /// <inheritdoc/>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Critical Code Smell", "S1541:Methods and properties should not be too complex", Justification = "Cannot be split due to complex switch")]
        public object GetParameterValue(string parameterName)
        {
            var parameter = GetParameter(parameterName);
            if (IsNull(parameter))
            {
                return default!;
            }

            object rawValue = parameter!.Value;

            object converted = parameter.OracleDbType switch
            {
                OracleDbType.Clob when parameter.Value is OracleClob clob && !clob.IsNull => HandleClobFile(clob),
                OracleDbType.NClob when rawValue is OracleClob nclob && !nclob.IsNull => nclob.Value,
                OracleDbType.Blob when rawValue is OracleBlob blob && !blob.IsNull => blob.Value,

                OracleDbType.Decimal when rawValue is OracleDecimal dec && !dec.IsNull => dec.Value,
                OracleDbType.Int16 when rawValue is OracleDecimal d && !d.IsNull => d.ToInt16(),
                OracleDbType.Int32 when rawValue is OracleDecimal d && !d.IsNull => d.ToInt32(),
                OracleDbType.Int64 when rawValue is OracleDecimal d && !d.IsNull => d.ToInt64(),

                OracleDbType.Varchar2 or
                OracleDbType.NVarchar2 or
                OracleDbType.Char or
                OracleDbType.NChar when rawValue is OracleString s && !s.IsNull => s.Value,

                OracleDbType.Date when rawValue is OracleDate od && !od.IsNull => od.Value,
                OracleDbType.TimeStamp when rawValue is OracleTimeStamp ts && !ts.IsNull => ts.Value,
                OracleDbType.TimeStampLTZ when rawValue is OracleTimeStampLTZ ts && !ts.IsNull => ts.Value,
                OracleDbType.TimeStampTZ when rawValue is OracleTimeStampTZ ts && !ts.IsNull => ts.Value,

                _ => rawValue
            };

            return converted;
        }


        private OracleParameter? GetParameter(string parameterName)
        {
            return _command.Parameters[parameterName];
        }

        private bool IsNull(OracleParameter? parameter)
        {
            return parameter == null || parameter.Value == null || parameter.Value == DBNull.Value;
        }

        /// <summary>
        /// Handle very large clob values, more than 1 MB
        /// </summary>
        /// <param name="clob"></param>
        /// <returns>Converted text</returns>
        [ExcludeFromCodeCoverage(Justification = "Difficult to unit test using OracleDb Command")]
        private static string HandleClobFile(OracleClob clob)
        {
            using (clob)
            {
                long length = clob.Length;  // number of characters in the CLOB
                string jsonResult = string.Empty;

                // e.g. less than 1 MB of text
#pragma warning disable S109 // Magic numbers should not be used
                if (length < 1_000_000)
                {
                    // Safe to just materialize
                    jsonResult = clob.Value;
                    return jsonResult;
                }
                else
                {
                    //Allocate buffer for characters
                    using (var reader = new StreamReader(clob, Encoding.Unicode))
                    {
                        jsonResult = reader.ReadToEnd();
                    }
                    return jsonResult;
                }
#pragma warning restore S109 // Magic numbers should not be used
            }
        }
    }
}
