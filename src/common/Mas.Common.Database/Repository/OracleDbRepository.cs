using Mas.Common.Database.Client;
using Mas.Common.Database.Extensions;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using MongoDB.Driver;
using Oracle.ManagedDataAccess.Client;
using Polly;
using Polly.Retry;
using System.Data;
using System.Net.Sockets;

namespace Mas.Common.Database.Repository
{
    /// <summary>
    /// Provides methods for executing Oracle database commands and queries using an injected <see cref="IDbClientFactory"/>.
    /// </summary>
    public class OracleDbRepository : IOracleDbRepository
    {
        /// <summary>
        /// The database client factory used to create commands and connections.
        /// </summary>
        private readonly IDbClientFactory _dbClientFactory;

        /// <summary>
        /// The OracleDb client connection used for database operations.
        /// </summary>
        private readonly OracleDbClientConnection _oracleDbClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDbRepository"/> class with the specified database client factory and Oracle client connection.
        /// </summary>
        /// <param name="dbClientFactory">The factory used to create database client connections.</param>
        /// <param name="oracleDbClient">The Oracle database client connection.</param>
        public OracleDbRepository(IDbClientFactory dbClientFactory, OracleDbClientConnection? oracleDbClient = null)
        {
            _dbClientFactory = dbClientFactory;
            _oracleDbClient = oracleDbClient ?? new OracleDbClientConnection(dbClientFactory);
        }

        /// <inheritdoc/>
        public virtual Task<OracleNonQueryResult> ExecuteFunctionNonQueryAsync(string parameterisedFunction, params OracleDbParameter[] parameters)
        {
            var sql = $"BEGIN {parameterisedFunction}; END;";
            return ExecuteNonQueryForTypeAsync(sql, CommandType.Text, parameters);
        }

        /// <inheritdoc/>
        public virtual Task<OracleNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters)
        {
            return ExecuteNonQueryForTypeAsync(sql, commandType, parameters);
        }

        /// <inheritdoc/>
        public virtual Task<OracleNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text)
        {
            return ExecuteNonQueryAsync(sql, commandType, []);
        }

        /// <inheritdoc/>
        public virtual Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters)
        {
            return ExecuteQueryForTypeAsync<T>(sql, commandType, parameters);
        }

        /// <inheritdoc/>
        public virtual Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text)
        {
            return ExecuteSqlQueryAsync<T>(sql, commandType, []);
        }

        /// <inheritdoc/>
        public virtual async Task<T?> ExecuteScalarAsync<T>(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters)
        {
            return await ExecuteScalerForTypeAsync<T>(sql, commandType, parameters);
        }

        /// <inheritdoc/>
        public virtual Task<T?> ExecuteScalarAsync<T>(string sql, CommandType commandType = CommandType.Text)
        {
            return ExecuteScalarAsync<T>(sql, commandType, []);
        }

        /// <inheritdoc/>
        public virtual async Task<T?> ExecuteSingleSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters)
        {
            var results = await ExecuteSqlQueryAsync<T>(sql, commandType, parameters);
            return results.FirstOrDefault() ?? default;
        }

        /// <inheritdoc/>
        public virtual async Task<T?> ExecuteSingleSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text)
        {
            return await ExecuteSingleSqlQueryAsync<T>(sql, commandType, []);
        }

        /// <inheritdoc/>
        public virtual Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(string procedureName, CommandType commandType = CommandType.StoredProcedure, params OracleDbParameter[] parameters)
        {
            return ExecuteQueryForTypeAsync<T>(procedureName, commandType, parameters);
        }

        /// <inheritdoc/>
        public virtual Task<OracleNonQueryResult> ExecuteStoredProcedureAsync(string procedureName, CommandType commandType = CommandType.StoredProcedure, params OracleDbParameter[] parameters)
        {
            return ExecuteNonQueryForTypeAsync(procedureName, commandType, parameters);
        }

        /// <inheritdoc/>
        public virtual async Task<T?> ExecuteFunctionAsync<T>(string functionName, CommandType commandType = CommandType.StoredProcedure, params OracleDbParameter[] parameters)
        {
            var connection = (OracleConnection)_oracleDbClient.GetConnection;
            try
            {
                await _oracleDbClient.OpenConnectionAsync();
                using (var command = _dbClientFactory.CreateCommand(functionName, connection))
                {
                    command.CommandType = commandType;
                    command.Parameters.MapParametersToCollection(parameters);
                    await command.ExecuteNonQueryAsync();

                    var respOutputParameter = command.GetParameterValue<T>("RETURN_VALUE");

                    return respOutputParameter;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error executing '{functionName}'", ex);
            }
            finally
            {
                await CloseConnectionAsync(connection);
            }
        }

        public virtual async Task<T> ExecuteWithPollyAsync<T>(Func<Task<T>> action, Func<int, Exception, int> retryAction)
        {
            var policy = CreatePolicy(retryAction);
            return await policy.ExecuteAsync(async () => await action());
        }

        /// <summary>
        /// Executes a query and maps the result to a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to map the result to.</typeparam>
        /// <param name="cmdType">The command type (Text or StoredProcedure).</param>
        /// <param name="sql">The SQL query or stored procedure name.</param>
        /// <param name="parameters">The parameters for the command.</param>
        /// <returns>A collection of mapped results.</returns>
        private async Task<IEnumerable<T>> ExecuteQueryForTypeAsync<T>(string sql, CommandType cmdType, IEnumerable<OracleDbParameter> parameters)
        {
            var connection = (OracleConnection)_oracleDbClient.GetConnection;
            try
            {
                await _oracleDbClient.OpenConnectionAsync();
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
                throw new InvalidOperationException($"Error executing '{sql}'", ex);
            }
            finally
            {
                await CloseConnectionAsync(connection);
            }
        }

        /// <summary>
        /// Executes a non-query command and returns the result.
        /// </summary>
        /// <param name="cmdType">The command type (Text or StoredProcedure).</param>
        /// <param name="sql">The SQL command or stored procedure name.</param>
        /// <param name="parameters">The parameters for the command.</param>
        /// <returns>The result of the non-query execution.</returns>
        private async Task<OracleNonQueryResult> ExecuteNonQueryForTypeAsync(string sql, CommandType cmdType, IEnumerable<OracleDbParameter> parameters)
        {
            var connection = (OracleConnection)_oracleDbClient.GetConnection;
            try
            {
                await _oracleDbClient.OpenConnectionAsync();
                using (var command = _dbClientFactory.CreateCommand(sql, connection))
                {
                    command.CommandType = cmdType;
                    command.Parameters.MapParametersToCollection(parameters);
                    var result = await command.ExecuteNonQueryAsync();

                    var responseParameters = MapResultOutputParameters(command);

                    return new OracleNonQueryResult(responseParameters, result);
                }

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error executing '{sql}'", ex);
            }
            finally
            {
                await CloseConnectionAsync(connection);
            }
        }


        /// <summary>
        /// Executes a scalar command and maps the result to type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to map the result to.</typeparam>
        /// <param name="cmdType">The command type (Text or StoredProcedure).</param>
        /// <param name="sql">The SQL query or stored procedure name.</param>
        /// <param name="parameters">The parameters for the command.</param>
        /// <returns>The mapped scalar result.</returns>
        private async Task<T?> ExecuteScalerForTypeAsync<T>(string sql, CommandType commandType, IEnumerable<OracleDbParameter> parameters)
        {
            var connection = (OracleConnection)_oracleDbClient.GetConnection;
            try
            {
                await _oracleDbClient.OpenConnectionAsync();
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
                throw new InvalidOperationException($"Error executing '{sql}'", ex);
            }
            finally
            {
                await CloseConnectionAsync(connection);
            }
        }

        private static List<OracleDbParameter> MapResultOutputParameters(IDataCommand command)
        {
            var respOutputParameters = command.Parameters!.Cast<OracleParameter>().Where(p => p.Direction is
            ParameterDirection.Output or ParameterDirection.InputOutput or ParameterDirection.ReturnValue);

            var responseParameters = new List<OracleDbParameter>();
            foreach (var p in respOutputParameters)
            {
                responseParameters.Add(new OracleDbParameter
                {
                    Name = p.ParameterName,
                    Type = p.OracleDbType,
                    Value = command.GetParameterValue(p.ParameterName),
                    Direction = p.Direction
                });
            }
            return responseParameters;
        }

        /// <summary>
        /// Closes and disposes the specified Oracle connection and command.
        /// </summary>
        /// <param name="connection">The Oracle connection to close.</param>
        /// <param name="command">The command to dispose.</param>
        private async Task CloseConnectionAsync(OracleConnection connection)
        {
            if (connection != null)
            {
                await _oracleDbClient.CloseConnectionAsync();
            }
        }

        private AsyncRetryPolicy CreatePolicy(Func<int, Exception, int> retryAction)
        {
            var policy = Policy
                .Handle<InvalidOperationException>(ex => ex != null && IsTransient(ex))
                .Or<TimeoutException>()
                .Or<SocketException>()
                .WaitAndRetryAsync(
                _dbClientFactory.GetDbConfiguration.RetryCount ?? 3,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, timespan, retryCount, context) =>
                {
                    retryAction(retryCount, exception);
                });
            return policy;
        }

        private bool IsTransient(Exception ex)
        {
            if (ex.InnerException is OracleException oracleException &&
                _dbClientFactory.GetDbConfiguration.HandleExceptionNumbers != null &&
                _dbClientFactory.GetDbConfiguration.HandleExceptionNumbers.Contains(oracleException.Number))
            {
                return true;
            }

            return false;
        }
    }
}
