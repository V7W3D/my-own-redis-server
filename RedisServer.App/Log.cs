namespace RedisServer.App;

public class Log
{
    private readonly LogLevel _level;
    private readonly DateTime _dateTime;
    private readonly string _message;

    public LogLevel Level => _level;
    public DateTime DateTime => _dateTime;
    public string Message => _message;

    public Log(LogLevel level, string message)
    {
        _level = level;
        _dateTime = DateTime.UtcNow;
        _message = message;
    }

    public string Format()
    {
        return $"{_dateTime} {LogLevelFormatter.Format(_level)} {_message}";
    }
}