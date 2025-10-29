using Mas.Common.Database.Model;
using System.Data;

namespace Mas.Common.Database.Interface
{
    /// <summary>
    /// Provides methods for executing Oracle database commands and queries.
    /// </summary>
    public interface IOracleDbRepository
    {
        /// <summary>
        /// Executes a parameterized Oracle function that does not return a value.
        /// </summary>
        /// <param name="parameterisedFunction">The function to execute, with parameters.</param>
        /// <param name="parameters">The parameters for the function.</param>
        /// <returns>The result of the non-query execution.</returns>
        Task<OracleNonQueryResult> ExecuteFunctionNonQueryAsync(string parameterisedFunction, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes an Oracle function and returns a value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return value.</typeparam>
        /// <param name="functionName">The name of the function to execute.</param>
        /// <param name="parameters">The parameters for the function.</param>
        /// <returns>The result of the function execution.</returns>
        Task<T?> ExecuteFunctionAsync<T>(string functionName, CommandType commandType = CommandType.StoredProcedure, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes an Oracle stored procedure that does not return a value.
        /// </summary>
        /// <param name="procedureName">The name of the stored procedure.</param>
        /// <param name="parameters">The parameters for the stored procedure.</param>
        /// <returns>The result of the non-query execution.</returns>
        Task<OracleNonQueryResult> ExecuteStoredProcedureAsync(string procedureName, CommandType commandType = CommandType.StoredProcedure, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes an Oracle stored procedure and returns a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return values.</typeparam>
        /// <param name="procedureName">The name of the stored procedure.</param>
        /// <param name="parameters">The parameters for the stored procedure.</param>
        /// <returns>A collection of results from the stored procedure.</returns>
        Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(string procedureName, CommandType commandType = CommandType.StoredProcedure, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL scalar query and returns a value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return value.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">The parameters for the query.</param>
        /// <returns>The result of the scalar query.</returns>
        Task<T?> ExecuteScalarAsync<T>(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL scalar query and returns a value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return value.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <returns>The result of the scalar query.</returns>
        Task<T?> ExecuteScalarAsync<T>(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Executes a SQL non-query command.
        /// </summary>
        /// <param name="sql">The SQL command to execute.</param>
        /// <returns>The result of the non-query execution.</returns>
        Task<OracleNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Executes a SQL non-query command with parameters.
        /// </summary>
        /// <param name="sql">The SQL command to execute.</param>
        /// <param name="parameters">The parameters for the command.</param>
        /// <returns>The result of the non-query execution.</returns>
        Task<OracleNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL query and returns a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return values.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <returns>A collection of results from the query.</returns>
        Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Executes a SQL query with parameters and returns a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return values.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">The parameters for the query.</param>
        /// <returns>A collection of results from the query.</returns>
        Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL query with parameters and returns a single value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return value.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">The parameters for the query.</param>
        /// <returns>The single result from the query.</returns>
        Task<T?> ExecuteSingleSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text, params OracleDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL query and returns a single value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the return value.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <returns>The single result from the query.</returns>
        Task<T?> ExecuteSingleSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Execute Command with Polly retry logic
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <param name="retryAction"></param>
        /// <returns></returns>
        Task<T> ExecuteWithPollyAsync<T>(Func<Task<T>> action, Func<int, Exception, int> retryAction);
    }
}
