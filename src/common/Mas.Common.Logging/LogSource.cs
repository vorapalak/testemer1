namespace Mas.Common.Logging
{
    public enum LogSource
    {
        None, // default to file log
        File,
        ApplicationInsights,
        Both
    }
}
