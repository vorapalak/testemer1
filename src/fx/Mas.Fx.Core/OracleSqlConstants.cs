namespace Mas.Fx.Core
{
    public static class OracleSqlConstants
    {
        public static string INIT_RESOURCE_FUNCTIONS => @"
                :result := SSC.LIB_MAS.INITRESOURCEFUNCTIONS(
                :p_api_version,
                :p_json_request,
                :p_response_code,
                :p_response_description)";

        public static string INIT_WORK_STATION => @"
                :result := SSC.LIB_MAS.INITWORKSTATION(
                :p_api_version,
                :p_location,
                :p_resource_group_id,
                :p_response_code,
                :p_response_description)";

        public static string INIT_WORK_UNIT_ITEMS => @"
                :result := SSC.LIB_MAS.INITWORKUNITITEMS(
                :p_api_version,
                :p_serial_number,
                :p_process_id,
                :p_response_code,
                :p_response_description)";

        public static string INIT_WRITE_RESULTS => @"
                :result := SSC.LIB_MAS.WRITERESULTS(
                :p_api_version,
                :p_json_request,
                :p_response_code,
                :p_response_description)";
    }
}
