using System.Text;
using System.Net.Sockets;
using System.Net;

namespace RedisServer.App;

public class ClientSession
{   
    private Stream _stream;
    private EndPoint? _endPoint;
    private Action<Log> _writeLog;

    public ClientSession(Stream stream, EndPoint? endPoint, Action<Log> writeLog)
    {
        _stream = stream;
        _endPoint = endPoint;
        _writeLog = writeLog;
    }

    public async Task RunAsync()
    {
        using Stream ownedStream = _stream; // Relies on Dispose not throwing (true for NetworkStream)
        try
        {
            _writeLog(new Log(LogLevel.Information, $"Client {_endPoint} connected"));
            byte[] buffer = new byte[256];
            while (true)
            {
                int count = await ownedStream.ReadAsync(buffer); // A single read doesn't always correspond to a full command
                if (count == 0)
                {
                    _writeLog(new Log(LogLevel.Information, $"Client {_endPoint} disconnected"));
                    break;
                }
                string data = Encoding.UTF8.GetString(buffer, 0, count);
                data = DebugText.EscapeCrLf(data);
                _writeLog(new Log(LogLevel.Trace, $"Received from {_endPoint}: {data}"));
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
                    _writeLog(new Log(LogLevel.Information, $"Client {_endPoint} disconnected abruptly ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))"));
                    break;
                case SocketFailureKind.NetworkError:
                    _writeLog(new Log(LogLevel.Warning, $"Connection to {_endPoint} lost due to network failure ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))"));
                    break;
                default:
                    _writeLog(new Log(LogLevel.Error, $"Unexpected socket error for {_endPoint}: {se.SocketErrorCode} ({(int)se.SocketErrorCode}) (native {se.NativeErrorCode}){Environment.NewLine}{e}"));
                    break;
            }
        }
        catch (Exception e)
        {
            _writeLog(new Log(LogLevel.Error, $"Unexpected error for {_endPoint}:{Environment.NewLine}{e}"));
        }
    }
}
