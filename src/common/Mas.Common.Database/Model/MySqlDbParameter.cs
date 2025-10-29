using MySqlConnector;
using System.Data;

namespace Mas.Common.Database.Model
{
    [CLSCompliant(false)]
    public class MySqlDbParameter
    {
        public MySqlDbParameter()
        {
            Name = string.Empty;
            Type = MySqlDbType.VarChar;
            Value = string.Empty;
            Direction = ParameterDirection.Input;
        }

        public string Name { get; set; }
        public MySqlDbType Type { get; set; }
        public object Value { get; set; }
        public int Size { get; set; }
        public ParameterDirection Direction { get; set; }
    }
}
