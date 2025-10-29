using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Xmtr.Ft1600.Exceptions;
namespace Mas.Xmtr.Ft1600.XmtrDb
{
    internal class MariaDbAction : IMariaDbAction
    {
        private readonly IMySqlDbRepository _mariaDbRepository;
        public MariaDbAction(IMySqlDbRepository mariaDbRepository)
        {
            this._mariaDbRepository = mariaDbRepository;
        }
        public int GetCommStatusByDisplayName(string displayName)
        {
            var response = _mariaDbRepository.ExecuteScaler<int>("Select GET_COMM_CHANNEL_STATUS_BY_DISPLAY_NAME(@val1)",
                new MySqlDbParameter
                {
                    Name = "@val1",
                    Direction = System.Data.ParameterDirection.Input,
                    Type = MySqlConnector.MySqlDbType.String,
                    Value = displayName

                });

            return response;
        }
        public void SetFieldValueByDisplayNameMBUS(string displayName, int fpMBusStartAddr, string fpMBusRegOrCoil, string fpNewValue, bool fpBlock, bool fpRaiseExceptionOnRejection)
        {
            var response = _mariaDbRepository.ExecuteStoredProcedure("SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS", new List<MySqlDbParameter> {
                new MySqlDbParameter
                {
                    Name = "FP_DISPLAY_NAME",
                    Direction = System.Data.ParameterDirection.Input,
                    Type = MySqlConnector.MySqlDbType.String,
                    Value = displayName
                },
                 new MySqlDbParameter
                {
                    Name = "FP_MBUS_STRT_ADDR",
                    Direction = System.Data.ParameterDirection.Input,
                    Type = MySqlConnector.MySqlDbType.Int32,
                    Value = fpMBusStartAddr
                },
                 new MySqlDbParameter
                {
                    Name = "FP_MBUS_REGISTER_OR_COIL",
                    Direction = System.Data.ParameterDirection.Input,
                    Type = MySqlConnector.MySqlDbType.String,
                    Value = fpMBusRegOrCoil
                },
                 new MySqlDbParameter
                {
                    Name = "FP_NEW_VALUE",
                    Direction = System.Data.ParameterDirection.Input,
                    Type = MySqlConnector.MySqlDbType.String,
                    Value = fpNewValue
                },
                 new MySqlDbParameter
                {
                    Name = "FP_BLOCK",
                    Direction = System.Data.ParameterDirection.Input,
                    Type = MySqlConnector.MySqlDbType.Int32,
                    Value = fpBlock ? 1 : 0
                },
                 new MySqlDbParameter {
                     Name = "FP_PROPOSED_VALUE_SEQ",
                     Direction = System.Data.ParameterDirection.Output,
                     Type = MySqlConnector.MySqlDbType.Int32
                 },
                 new MySqlDbParameter {
                     Name = "FP_RESPONSE_CODE",
                     Direction = System.Data.ParameterDirection.Output,
                     Type = MySqlConnector.MySqlDbType.Int32
                 },
                 new MySqlDbParameter {
                     Name = "FP_RESPONSE_STRING",
                     Direction = System.Data.ParameterDirection.Output,
                     Type = MySqlConnector.MySqlDbType.String
                 }
            });

            var lvResponseString = response.ResponseParameters.FirstOrDefault(x => x.Name.Equals("FP_RESPONSE_STRING", StringComparison.OrdinalIgnoreCase))?.Value as string;

            if (string.IsNullOrEmpty(lvResponseString) && fpRaiseExceptionOnRejection)
            {
                //// Throw Specialized Exception
                throw new MariaDbActionException($"Modbus Value rejected by transmitter: {fpMBusRegOrCoil}{fpMBusStartAddr} = {fpNewValue} {lvResponseString}");
            }
        }

    }
}
