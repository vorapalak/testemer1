using Mas.Common.Database.Model;
using MySqlConnector;
using System.Data;

namespace Mas.Common.Database.Extensions
{
    /// <summary>
    /// Extension methods for adding <see cref="MySqlDbParameter"/> instances to a parameter list.
    /// </summary>
    [CLSCompliant(false)]
    public static class MySqlDbParameterExtensions
    {
        /// <summary>
        /// Adds a <see cref="MySqlDbParameter"/> with the specified name and type.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The MySQL database type.</param>
        public static void AddParam(this IList<MySqlDbParameter> parameters, string parameterName, MySqlDbType dbType)
        {
            parameters.Add(new MySqlDbParameter { Name = parameterName, Type = dbType });
        }

        /// <summary>
        /// Adds a <see cref="MySqlDbParameter"/> with the specified name, type, and size.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The MySQL database type.</param>
        /// <param name="size">The size of the parameter.</param>
        public static void AddParam(this IList<MySqlDbParameter> parameters, string parameterName, MySqlDbType dbType, int size)
        {
            parameters.Add(new MySqlDbParameter { Name = parameterName, Type = dbType, Size = size });
        }

        /// <summary>
        /// Adds a <see cref="MySqlDbParameter"/> with the specified name, type, and direction.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The MySQL database type.</param>
        /// <param name="direction">The direction of the parameter.</param>
        public static void AddParam(this IList<MySqlDbParameter> parameters, string parameterName, MySqlDbType dbType, ParameterDirection direction)
        {
            parameters.Add(new MySqlDbParameter { Name = parameterName, Type = dbType, Direction = direction });
        }

        /// <summary>
        /// Adds a <see cref="MySqlDbParameter"/> with the specified name, type, value, and direction.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The MySQL database type.</param>
        /// <param name="obj">The value of the parameter.</param>
        /// <param name="direction">The direction of the parameter.</param>
        public static void AddParam(this IList<MySqlDbParameter> parameters, string parameterName, MySqlDbType dbType, object obj, ParameterDirection direction)
        {
            parameters.Add(new MySqlDbParameter { Name = parameterName, Type = dbType, Direction = direction, Value = obj });
        }

        /// <summary>
        /// Adds a <see cref="MySqlDbParameter"/> with the specified name, type, size, value, and direction.
        /// </summary>
        /// <param name="parameters">The parameter list.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <param name="dbType">The MySQL database type.</param>
        /// <param name="size">The size of the parameter.</param>
        /// <param name="obj">The value of the parameter.</param>
        /// <param name="direction">The direction of the parameter.</param>
        public static void AddParam(this IList<MySqlDbParameter> parameters, string parameterName, MySqlDbType dbType, int size, object obj, ParameterDirection direction)
        {
            parameters.Add(new MySqlDbParameter { Name = parameterName, Type = dbType, Direction = direction, Size = size, Value = obj });
        }
    }
}
