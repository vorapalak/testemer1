using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Mas.Common.Database.Model
{
    public class OracleDbParameter
    {
        public OracleDbParameter()
        {
            Name = string.Empty;
            Type = OracleDbType.Varchar2;
            Value = string.Empty;
            Direction = ParameterDirection.Input;
        }

        public string Name { get; set; }
        public OracleDbType Type { get; set; }
        public object Value { get; set; }
        public int Size { get; set; }
        public ParameterDirection Direction { get; set; }
    }
}
