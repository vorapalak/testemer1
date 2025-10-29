using Mas.Common.Database.Model;
using System.Data;

namespace Mas.Common.Database.Interface
{
    /// <summary>
    /// Provides an interface for executing MySQL database operations, including stored procedures, queries, and non-query commands.
    /// </summary>
    [CLSCompliant(false)]
    public interface IMySqlDbRepository
    {
        /// <summary>
        /// Executes a stored procedure asynchronously and returns the result as a <see cref="MySqlNonQueryResult"/>.
        /// </summary>
        /// <param name="procedureName">The name of the stored procedure to execute.</param>
        /// <param name="parameters">The parameters to pass to the stored procedure.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="MySqlNonQueryResult"/> as the result.</returns>
        Task<MySqlNonQueryResult> ExecuteStoredProcedureAsync(string procedureName, CommandType commandType = CommandType.StoredProcedure, params MySqlDbParameter[] parameters);

        /// <summary>
        /// Executes a stored procedure asynchronously and returns the result as a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the result objects.</typeparam>
        /// <param name="procedureName">The name of the stored procedure to execute.</param>
        /// <param name="parameters">The parameters to pass to the stored procedure.</param>
        /// <returns>A task representing the asynchronous operation, with a collection of <typeparamref name="T"/> as the result.</returns>
        Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(string procedureName, CommandType commandType = CommandType.StoredProcedure, params MySqlDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL query asynchronously and returns a single result of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the result object.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">The parameters to pass to the query.</param>
        /// <returns>A task representing the asynchronous operation, with a single <typeparamref name="T"/> as the result.</returns>
        Task<T> ExecuteSqlSingleAsync<T>(string sql, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL query asynchronously and returns a single result of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the result object.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <returns>A task representing the asynchronous operation, with a single <typeparamref name="T"/> as the result.</returns>
        Task<T> ExecuteSqlSingleAsync<T>(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Executes a non-query SQL command asynchronously and returns the result as a <see cref="MySqlNonQueryResult"/>.
        /// </summary>
        /// <param name="sql">The SQL command to execute.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="MySqlNonQueryResult"/> as the result.</returns>
        Task<MySqlNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Executes a non-query SQL command asynchronously with parameters and returns the result as a <see cref="MySqlNonQueryResult"/>.
        /// </summary>
        /// <param name="sql">The SQL command to execute.</param>
        /// <param name="parameters">The parameters to pass to the command.</param>
        /// <returns>A task representing the asynchronous operation, with a <see cref="MySqlNonQueryResult"/> as the result.</returns>
        Task<MySqlNonQueryResult> ExecuteNonQueryAsync(string sql, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters);

        /// <summary>
        /// Executes a SQL query asynchronously and returns the results as a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the result objects.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <returns>A task representing the asynchronous operation, with a collection of <typeparamref name="T"/> as the result.</returns>
        Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Executes a SQL query asynchronously with parameters and returns the results as a collection of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the result objects.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">The parameters to pass to the query.</param>
        /// <returns>A task representing the asynchronous operation, with a collection of <typeparamref name="T"/> as the result.</returns>
        Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters);

        /// <summary>
        /// Executes a scalar function asynchronously and returns the result of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the result object.</typeparam>
        /// <param name="functionName">The name of the scalar function to execute.</param>
        /// <param name="parameters">The parameters to pass to the function.</param>
        /// <returns>A task representing the asynchronous operation, with a single <typeparamref name="T"/> as the result.</returns>
        Task<T?> ExecuteScalarAsync<T>(string functionName, CommandType commandType = CommandType.Text, params MySqlDbParameter[] parameters);
    }
}
