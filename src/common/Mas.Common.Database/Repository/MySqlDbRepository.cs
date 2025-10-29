using Mas.Common.Database.Client;
using Mas.Common.Database.Extensions;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using MongoDB.Driver;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Database.Repository
{
    /// <summary>
    /// Provides an implementation for executing MySQL database operations, including stored procedures, queries, and non-query commands.
    /// </summary>
    [CLSCompliant(false)]
    public class MySqlDbRepository : IMySqlDbRepository
    {
        /// <summary>
        /// The database client factory used to create commands and connections.
        /// </summary>
        private readonly IDbClientFactory _dbClientFactory;

        /// <summary>
        /// The MariaDb client connection used for database operations.
        /// </summary>
        private readonly MariaDbClientConnection _mariaDbClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="MySqlDbRepository"/> class with the specified database client factory and MariaDB client connection.
        /// </summary>
        /// <param name="dbClientFactory">The database client factory.</param>
        /// <param name="mariaDbClient">The MariaDB client connection.</param>
        public MySqlDbRepository(IDbClientFactory dbClientFactory, MariaDbClientConnection? mariaDbClient = null)
        {
            _dbClientFactory = dbClientFactory;
            _mariaDbClient = mariaDbClient ?? new MariaDbClientConnection(dbClientFactory);
        }

        /// <inheritdoc/>
        public async Task<MySqlNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters)
        {
            return await ExecuteSqlNonQueryForTypeAsync(commandType, sql, parameters);
        }

        /// <inheritdoc/>
        public async Task<MySqlNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text)
        {
            return await ExecuteNonQueryAsync(sql, commandType, []);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters)
        {
            return await ExecuteSqlQueryForTypeAsync<T>(sql, commandType, parameters);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text)
        {
            return await ExecuteSqlQueryAsync<T>(sql, commandType, []);
        }

        /// <inheritdoc/>
        public async Task<T> ExecuteSqlSingleAsync<T>(string sql, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters)
        {
            var result = await ExecuteSqlQueryForTypeAsync<T>(sql, commandType, parameters);
            return result.First();
        }

        /// <inheritdoc/>
        public async Task<T> ExecuteSqlSingleAsync<T>(string sql, CommandType commandType = CommandType.Text)
        {
            return await ExecuteSqlSingleAsync<T>(sql, commandType, []);
        }

        /// <inheritdoc/>
        public async Task<MySqlNonQueryResult> ExecuteStoredProcedureAsync(string procedureName, CommandType commandType = CommandType.StoredProcedure, params MySqlDbParameter[] parameters)
        {
            return await ExecuteSqlNonQueryForTypeAsync(commandType, procedureName, parameters);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(string procedureName, CommandType commandType = CommandType.StoredProcedure, params MySqlDbParameter[] parameters)
        {
            return await ExecuteSqlQueryForTypeAsync<T>(procedureName, commandType, parameters);
        }

        /// <inheritdoc/>
        public async Task<T?> ExecuteScalarAsync<T>(string functionName, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters)
        {
            return await ExecuteScalarForTypeAsync<T>(functionName, commandType, parameters);
        }

        /// <summary>
        /// Executes a SQL query asynchronously and maps the result to a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to map the result to.</typeparam>
        /// <param name="cmdType">The command type (Text or StoredProcedure).</param>
        /// <param name="sql">The SQL query or stored procedure name.</param>
        /// <param name="parameters">The parameters for the command.</param>
        /// <returns>A task representing the asynchronous operation, with a collection of <typeparamref name="T"/> as the result.</returns>
        /// <exception cref="InvalidOperationException">Thrown when an error occurs during execution.</exception>
        private async Task<IEnumerable<T>> ExecuteSqlQueryForTypeAsync<T>(string sql, CommandType cmdType, params MySqlDbParameter[] parameters)
        {
            var connection = (MySqlConnection)_mariaDbClient.GetConnection;
            try
            {
                await _mariaDbClient.OpenConnectionAsync();
                using (var command = _dbClientFactory.CreateCommand(sql, connection))
                {
                    command.CommandType = cmdType;
                    command.Parameters.MapParametersToCollection(parameters);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        return reader.MapToList<T>();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed, e.g., log them
                throw new InvalidOperationException($"Error executing '{sql}'", ex);
            }
            finally
            {
                await CloseConnnectionAsync(connection);
            }
        }

        /// <summary>
        /// Executes a non-query SQL command asynchronously and returns the result.
        /// </summary>
        /// <param name="cmdType">The command type (Text or StoredProcedure).</param>
        /// <param name="sql">The SQL command or stored procedure name.</param>
        /// <param name="parameters">The parameters for the command.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="MySqlNonQueryResult"/> as the result.</returns>
        /// <exception cref="InvalidOperationException">Thrown when an error occurs during execution.</exception>
        private async Task<MySqlNonQueryResult> ExecuteSqlNonQueryForTypeAsync(CommandType cmdType, string sql, params MySqlDbParameter[] parameters)
        {
            var connection = (MySqlConnection)_mariaDbClient.GetConnection;
            try
            {
                await _mariaDbClient.OpenConnectionAsync();
                using (var command = _dbClientFactory.CreateCommand(sql, connection))
                {
                    command.CommandType = cmdType;
                    command.Parameters.MapParametersToCollection(parameters);
                    var result = await command.ExecuteNonQueryAsync();

                    return new MySqlNonQueryResult(command.Parameters.Cast<MySqlParameter>()
                        .Where(p => p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput)
                        .Select(p => new MySqlDbParameter
                        {
                            Name = p.ParameterName,
                            Type = p.MySqlDbType,
                            Value = p.Value!,
                            Direction = p.Direction
                        }), result);
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed, e.g., log them
                throw new InvalidOperationException($"Error executing '{sql}'", ex);
            }
            finally
            {
                await CloseConnnectionAsync(connection);
            }
        }

        /// <summary>
        /// Executes a scalar SQL function asynchronously and returns the result of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to map the result to.</typeparam>
        /// <param name="sql">The SQL function or query.</param>
        /// <param name="parameters">The parameters for the function.</param>
        /// <returns>A task representing the asynchronous operation, with a single <typeparamref name="T"/> as the result.</returns>
        /// <exception cref="InvalidOperationException">Thrown when an error occurs during execution.</exception>
        private async Task<T?> ExecuteScalarForTypeAsync<T>(string sql, CommandType commandType, params MySqlDbParameter[] parameters)
        {
            var connection = (MySqlConnection)_mariaDbClient.GetConnection;
            try
            {
                await _mariaDbClient.OpenConnectionAsync();
                using (var command = _dbClientFactory.CreateCommand(sql, connection))
                {
                    command.CommandType = commandType;
                    command.Parameters.MapParametersToCollection(parameters);
                    var result = await command.ExecuteScalarAsync();

                    return result == DBNull.Value ? default : result!.Map<T>();
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed, e.g., log them
                throw new InvalidOperationException($"Error executing '{sql}'", ex);
            }
            finally
            {
                await CloseConnnectionAsync(connection);
            }
        }

        /// <summary>
        /// Closes and disposes the database connection and command asynchronously.
        /// </summary>
        /// <param name="connection">The database connection to close.</param>
        /// <param name="command">The command to dispose.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task CloseConnnectionAsync(MySqlConnection connection)
        {
            if (connection != null)
            {
                await _mariaDbClient.CloseConnectionAsync();
            }
        }
    }
}
