using Mas.Common.Database.Model;
using System.Data;
using System.Globalization;
using System.Reflection;

namespace Mas.Common.Database.Extensions
{
    public static class DbExtensions
    {
        /// <summary>
        /// Maps the data from an <see cref="IDataReader"/> to a list of objects of type <typeparamref name="T"/>.
        /// If <typeparamref name="T"/> is a basic type, maps the first column value directly.
        /// Otherwise, maps columns to properties by name.
        /// </summary>
        /// <typeparam name="T">The type to map the data to.</typeparam>
        /// <param name="reader">The data reader containing the data.</param>
        /// <returns>An <see cref="IEnumerable{T}"/> containing the mapped objects.</returns>
        public static IEnumerable<T> MapToList<T>(this IDataReader reader)
        {
            var results = new List<T>();
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var columnNames = new HashSet<string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                columnNames.Add(reader.GetName(i).ToLower(CultureInfo.InvariantCulture));
            }

            while (reader.Read())
            {
                if (typeof(T).IsBasicType())
                {
                    // If T is a basic type, we can directly read the value
                    var value = reader.GetValue(0);
                    if (value == DBNull.Value)
                    {
                        continue;
                    }
                    results.Add((T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture));
#pragma warning disable S3626 // Jump statements should not be redundant
                    continue;
#pragma warning restore S3626 // Jump statements should not be redundant
                }
                else
                {
                    var item = Activator.CreateInstance<T>();

                    foreach (var (prop, value) in from prop in props
                                                  where columnNames.Contains(prop.Name.ToLower(CultureInfo.InvariantCulture)) && !reader.IsDBNull(reader.GetOrdinal(prop.Name))
                                                  let value = reader.GetValue(reader.GetOrdinal(prop.Name))
                                                  select (prop, value))
                    {
                        prop.SetValue(item, Convert.ChangeType(value, prop.PropertyType, CultureInfo.InvariantCulture));
                    }

                    results.Add(item);
                }
            }

            return results;
        }

        /// <summary>
        /// Converts the specified object to the specified type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type to convert the value to.</typeparam>
        /// <param name="value">The value to convert.</param>
        /// <returns>The converted value of type <typeparamref name="T"/>.</returns>
        public static T? Map<T>(this object value)
        {
            return (T)Convert.ChangeType(value, typeof(T))!;
        }

        /// <summary>
        /// Maps a collection of <see cref="MySqlDbParameter"/> objects to an <see cref="IDataParameterCollection"/>.
        [CLSCompliant(false)]
        public static void MapParametersToCollection(this IDataParameterCollection collection, IEnumerable<MySqlDbParameter> parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            foreach (var param in parameters)
            {
                var mySqlParam = new MySqlConnector.MySqlParameter(param.Name, param.Type)
                {
                    Value = param.Value ?? DBNull.Value,
                    Direction = param.Direction,
                    Size = param.Size
                };
                collection?.Add(mySqlParam);
            }
        }

        /// <summary>
        /// Maps a collection of <see cref="OracleDbParameter"/> objects to an <see cref="IDataParameterCollection"/>.
        /// </summary>
        /// <param name="collection">The parameter collection to add to.</param>
        /// <param name="parameters">The Oracle parameters to map.</param>
        public static void MapParametersToCollection(this IDataParameterCollection collection, IEnumerable<OracleDbParameter> parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            foreach (var param in parameters)
            {
                var oracleParam = new Oracle.ManagedDataAccess.Client.OracleParameter(param.Name, param.Type)
                {
                    Value = param.Value ?? DBNull.Value, // Fix for CS8601: Assign DBNull.Value if param.Value is null
                    Direction = param.Direction,
                    Size = param.Size
                };
                collection?.Add(oracleParam);
            }
        }

        /// <summary>
        /// Determines whether the specified type is a basic type (primitive, string, DateTime, Guid, or decimal).
        /// </summary>
        /// <param name="type">The type to check.</param>
        /// <returns><c>true</c> if the type is basic; otherwise, <c>false</c>.</returns>
        private static bool IsBasicType(this Type type)
        {
            bool isBasic = type.IsPrimitive;

            if (!isBasic)
            {
                switch (Type.GetTypeCode(type))
                {
                    case TypeCode.String:
                    case TypeCode.DateTime:
                    case TypeCode.Object when type == typeof(Guid):
                    case TypeCode.Decimal:
                        isBasic = true;
                        break;
                    default:
                        isBasic = false;
                        break;
                }
            }
            return isBasic;
        }
    }
}
