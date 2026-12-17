namespace RedisServer.App;

public enum LogLevel {Trace, Information, Warning, Error};

public static class LogLevelFormatter
{
    public static string Format(LogLevel level) => level switch
    {
        LogLevel.Trace => "[TRACE]",
        LogLevel.Information => "[INFO]",
        LogLevel.Warning => "[WARN]",
        LogLevel.Error => "[ERROR]",
        _ => "[UNKNOWN]",
    };
}