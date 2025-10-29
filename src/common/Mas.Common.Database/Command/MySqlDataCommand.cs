using Mas.Common.Database.Interface;
using Mas.Common.Guard;
using MySqlConnector;
using System.Data;
using System.Data.Common;
using System.Globalization;

namespace Mas.Common.Database.Command
{
    /// <summary>
    /// Represents a MySQL database command that can be executed asynchronously.
    /// </summary>
    public class MySqlDataCommand : IDataCommand
    {
        private readonly MySqlCommand _command;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="MySqlDataCommand"/> class with the specified command text and connection.
        /// </summary>
        /// <param name="commandText">The text of the command to execute.</param>
        /// <param name="connection">The database connection to associate with the command.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="connection"/> is null.</exception>
        public MySqlDataCommand(string? commandText, IDbConnection? connection)
        {
            var sqlConnection = Verify.If.Null(connection, nameof(connection), "Connection cannot be empty.");
            _command = new MySqlCommand(commandText, (MySqlConnection)sqlConnection);
        }

        /// <inheritdoc/>
        public CommandType CommandType { get => _command.CommandType; set => _command.CommandType = value; }

        /// <inheritdoc/>
        public DbParameterCollection Parameters => _command.Parameters;

        /// <inheritdoc/>
        public virtual async Task<DbDataReader> ExecuteReaderAsync(CancellationToken cancellationToken = default) => await _command.ExecuteReaderAsync(cancellationToken);

        /// <inheritdoc/>
        public virtual async Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken = default) => await _command.ExecuteNonQueryAsync(cancellationToken);

        /// <inheritdoc/>
        public virtual async Task<object?> ExecuteScalarAsync(CancellationToken cancellationToken = default) => await _command.ExecuteScalarAsync(cancellationToken);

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Critical Code Smell", "S1067:Expressions should not be too complex", Justification = "To handle type conversion with parameter value")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Critical Code Smell", "S1541:Methods and properties should not be too complex", Justification = "Cannot be split due to complex switch")]
        public object GetParameterValue(string parameterName)
        {
            var parameter = _command.Parameters[parameterName];
            if (parameter == null || parameter.Value == DBNull.Value || parameter.Value == null)
            {
                return default!;
            }
            object rawValue = parameter.Value;

            object converted = parameter.MySqlDbType switch
            {
                MySqlDbType.Blob or
                MySqlDbType.LongBlob or
                MySqlDbType.MediumBlob or
                MySqlDbType.TinyBlob => rawValue as byte[] ?? [],

                MySqlDbType.Decimal or
                MySqlDbType.NewDecimal => Convert.ToDecimal(rawValue, CultureInfo.InvariantCulture),

                MySqlDbType.Int16 => Convert.ToInt16(rawValue, CultureInfo.InvariantCulture),
                MySqlDbType.Int24 or
                MySqlDbType.Int32 => Convert.ToInt32(rawValue, CultureInfo.InvariantCulture),
                MySqlDbType.Int64 => Convert.ToInt64(rawValue, CultureInfo.InvariantCulture),

                MySqlDbType.Float => Convert.ToSingle(rawValue, CultureInfo.InvariantCulture),
                MySqlDbType.Double => Convert.ToDouble(rawValue, CultureInfo.InvariantCulture),

                MySqlDbType.VarChar or
                MySqlDbType.VarString or
                MySqlDbType.String or
                MySqlDbType.Text or
                MySqlDbType.LongText or
                MySqlDbType.MediumText or
                MySqlDbType.TinyText => rawValue.ToString() ?? string.Empty,

                MySqlDbType.Date or
                MySqlDbType.DateTime or
                MySqlDbType.Timestamp => Convert.ToDateTime(rawValue, CultureInfo.InvariantCulture),

                MySqlDbType.Time => rawValue is TimeSpan ts ? ts : TimeSpan.Parse(rawValue.ToString()!, CultureInfo.InvariantCulture),

                MySqlDbType.Bit => rawValue is bool b ? b : Convert.ToBoolean(rawValue, CultureInfo.InvariantCulture),

                MySqlDbType.Year => Convert.ToInt32(rawValue, CultureInfo.InvariantCulture),

                MySqlDbType.JSON => rawValue.ToString() ?? string.Empty,

                _ => rawValue
            };

            return converted;
        }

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
}
