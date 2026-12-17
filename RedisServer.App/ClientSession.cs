using System.Text;
using System.Net.Sockets;
using System.Net;

namespace RedisServer.App;

public class ClientSession
{   
    private readonly Stream _stream;
    private readonly EndPoint? _endPoint;
    private readonly Action<Log> _writeLog;

    public ClientSession(Stream stream, EndPoint? endPoint, Action<Log> writeLog)
    {
        _stream = stream;
        _endPoint = endPoint;
        _writeLog = writeLog;
        _writeLog = writeLog;
    }

    public async Task RunAsync()
    {
        using Stream ownedStream = _stream; // Relies on Dispose not throwing (true for NetworkStream)
        try
        {
            _writeLog(new Log(LogLevel.Information, "Client connected", _endPoint));
            byte[] buffer = new byte[256];
            while (true)
            {
                int count = await ownedStream.ReadAsync(buffer); // A single read doesn't always correspond to a full command
                if (count == 0)
                {
                    _writeLog(new Log(LogLevel.Information, "Client disconnected", _endPoint));
                    break;
                }
                string data = Encoding.UTF8.GetString(buffer, 0, count);
                data = DebugText.EscapeCrLf(data);
                _writeLog(new Log(LogLevel.Trace, $"Received: {data}", _endPoint));
                byte[] response = Encoding.UTF8.GetBytes("+PONG\r\n");
                await ownedStream.WriteAsync(response);
            }
        }
        catch (IOException e) when (e.InnerException is SocketException se) // NetworkStream always wraps socket errors in an IOException
        {
            SocketFailureKind failure = SocketFailureClassifier.Classify(se.SocketErrorCode);
            switch (failure)
            {
                case SocketFailureKind.PeerDisconnected:
                    _writeLog(new Log(LogLevel.Information, $"Client disconnected abruptly ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))", _endPoint));
                    break;
                case SocketFailureKind.NetworkError:
                    _writeLog(new Log(LogLevel.Warning, $"Connection lost due to network failure ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))", _endPoint));
                    break;
                default:
                    _writeLog(new Log(LogLevel.Error, $"Unexpected socket error: {se.SocketErrorCode} ({(int)se.SocketErrorCode}) (native {se.NativeErrorCode}){Environment.NewLine}{e}", _endPoint));
                    break;
            }
        }
        catch (Exception e)
        {
            _writeLog(new Log(LogLevel.Error, $"Unexpected error:{Environment.NewLine}{e}", _endPoint));
        }
    }
}
