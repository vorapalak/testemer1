using System.Diagnostics.CodeAnalysis;

namespace Mas.Fx.Shell.Helpers
{
    [ExcludeFromCodeCoverage(Justification = "Helper class containing only constant strings.")]
    public static class MasFxMessageHelper
    {
        public static string ShortCircuitStartingUp => "Application short circuit initiated...";
        public static string ApplicationStartingUp => "Application launch and initialization starting up...";
        public static string CatastrophicApplicationStartupFailure => "Catastrophic failure during application startup.";
        public static string FatalErrorOccurred => "Fatal error occurred.";
        public static string IgnoreMasAzureApiSslErrors => "Configuration setting IgnoreMasAzureApiSslErrors is true. This will allow invalid SSL certificates to be accepted when calling the MAS Azure API. This setting should not be used in production.";
        public static string CatastrophicMainWindowFailure => "Catastrophic failure during main window load.";
        public static string CheckLogs => "Please check logs for more details.";
        public static string CloseAndFlushStartUpLogger => "StartUp Logger will closed and flushed.";
    }
}
