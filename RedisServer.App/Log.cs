using System.Net;

namespace RedisServer.App;

public class Log
{
    private readonly LogLevel _level;
    private readonly DateTime _dateTime;
    private readonly EndPoint? _endPoint;
    private readonly string _message;

    public LogLevel Level => _level;
    public DateTime DateTime => _dateTime;
    public EndPoint? EndPoint => _endPoint;
    public string Message => _message;

    public Log(LogLevel level, string message, EndPoint? endPoint = null)
    {
        _level = level;
        _dateTime = DateTime.UtcNow;
        _message = message;
        _endPoint = endPoint;
    }

    public string Format()
    {
        return $"{_dateTime:O} {LogLevelFormatter.Format(_level)} {_endPoint} {_message}";
    }
}