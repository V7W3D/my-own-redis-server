using System.Text;
using System.Net.Sockets;
using System.Net;

namespace RedisServer.App;

public class ClientSession
{   
    private Stream _stream;
    private EndPoint? _endPoint;

    public ClientSession(Stream stream, EndPoint? endPoint)
    {
        _stream = stream;
        _endPoint = endPoint;
    }

    public async Task RunAsync()
    {
        Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {_endPoint} connected");
        using Stream ownedStream = _stream; // Relies on Dispose not throwing (true for NetworkStream)
        try
        {
            byte[] buffer = new byte[256];
            while (true)
            {
                int count = await ownedStream.ReadAsync(buffer); // A single read doesn't always correspond to a full command
                if (count == 0)
                {
                    Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {_endPoint} disconnected");
                    break;
                }
                string data = Encoding.UTF8.GetString(buffer, 0, count);
                data = DebugText.EscapeCrLf(data);
                Console.WriteLine($"{DateTime.UtcNow:O} [TRACE] Received from {_endPoint}: {data}");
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
                    Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {_endPoint} disconnected abruptly ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))");
                    break;
                case SocketFailureKind.NetworkError:
                    Console.Error.WriteLine($"{DateTime.UtcNow:O} [WARN] Connection to {_endPoint} lost due to network failure ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))");
                    break;
                default:
                    Console.Error.WriteLine($"{DateTime.UtcNow:O} [ERROR] Unexpected socket error for {_endPoint}: {se.SocketErrorCode} ({(int)se.SocketErrorCode}) (native {se.NativeErrorCode}){Environment.NewLine}{e}");
                    break;
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"{DateTime.UtcNow:O} [ERROR] Unexpected error for {_endPoint}:{Environment.NewLine}{e}");
        }
    }
}
