namespace Mas.Api.Core
{
    public static class Constants
    {
        public static string Success => "Success";
        public static string Failed => "Failed";
        public static string Error => "Unknown Error";
        public static string NotFoundMessage => "No record found";
        public static string Forbidden => "Forbidden";
        public static string Unauthorized => "Unauthorized";
        public static string InvalidRequest => "Invalid request";
        public static string UnprocessableContent => "Semantic error";
        public static string appInConn => "akv-app-insights-connection-string";
                       
        // Headers     
        public static string MachineNameHeader => "x-mas-machine-name";
        public static string MachinePasswordHeader => "x-mas-machine-password";
                       
        // HttpContext  item keys
        public static string MachineNameItemKey => "MAS_MACHINE_NAME";
        public static string MachinePasswordItemKey => "MAS_MACHINE_PASSWORD";
    }
}
