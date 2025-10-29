using Mas.Common.Database.Model;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Mas.Common.Database.Extensions
{
    /// <summary>
    /// Extension methods for adding <see cref="OracleDbParameter"/> instances to a parameter list.
    /// </summary>
    public static class OracleDbParameterExtensions
    {
        /// <summary>
        /// Adds a new <see cref="OracleDbParameter"/> with the specified name and type.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The Oracle database type.</param>
        public static void AddParam(this IList<OracleDbParameter> parameters, string parameterName, OracleDbType dbType)
        {
            parameters.Add(new OracleDbParameter { Name = parameterName, Type = dbType });
        }

        /// <summary>
        /// Adds a new <see cref="OracleDbParameter"/> with the specified name, type, and size.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The Oracle database type.</param>
        /// <param name="size">The size of the parameter.</param>
        public static void AddParam(this IList<OracleDbParameter> parameters, string parameterName, OracleDbType dbType, int size)
        {
            parameters.Add(new OracleDbParameter { Name = parameterName, Type = dbType, Size = size });
        }

        /// <summary>
        /// Adds a new <see cref="OracleDbParameter"/> with the specified name, type, and direction.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The Oracle database type.</param>
        /// <param name="direction">The direction of the parameter.</param>
        public static void AddParam(this IList<OracleDbParameter> parameters, string parameterName, OracleDbType dbType, ParameterDirection direction)
        {
            parameters.Add(new OracleDbParameter { Name = parameterName, Type = dbType, Direction = direction });
        }

        /// <summary>
        /// Adds a new <see cref="OracleDbParameter"/> with the specified name, type, value, and direction.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The Oracle database type.</param>
        /// <param name="obj">The value of the parameter.</param>
        /// <param name="direction">The direction of the parameter.</param>
        public static void AddParam(this IList<OracleDbParameter> parameters, string parameterName, OracleDbType dbType, object obj, ParameterDirection direction)
        {
            parameters.Add(new OracleDbParameter { Name = parameterName, Type = dbType, Direction = direction, Value = obj });
        }

        /// <summary>
        /// Adds a new <see cref="OracleDbParameter"/> with the specified name, type, size, value, and direction.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The Oracle database type.</param>
        /// <param name="size">The size of the parameter.</param>
        /// <param name="obj">The value of the parameter.</param>
        /// <param name="direction">The direction of the parameter.</param>
        public static void AddParam(this IList<OracleDbParameter> parameters, string parameterName, OracleDbType dbType, int size, object obj, ParameterDirection direction)
        {
            parameters.Add(new OracleDbParameter { Name = parameterName, Type = dbType, Direction = direction, Size = size, Value = obj });
        }
    }
}
