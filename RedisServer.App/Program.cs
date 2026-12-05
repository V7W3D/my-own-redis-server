using System.Net.Sockets;
using System.Net;
using System.Text;
using RedisServer.App;

const int port = 6380;
try
{
    using TcpListener server = new TcpListener(IPAddress.Loopback, port);
    server.Start();

    while (true)
    {
        using TcpClient client = await server.AcceptTcpClientAsync();
        Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {client.Client.RemoteEndPoint} connected");

        NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[256];
        int count = 1;
        while (true)
        {
            try
            {
                count = await stream.ReadAsync(buffer); // A single read doesn't always correspond to a full command
                if (count == 0) break;
                string data = Encoding.UTF8.GetString(buffer, 0, count);
                data = DebugText.EscapeCrLf(data);
                Console.WriteLine($"{DateTime.UtcNow:O} [TRACE] Received: {data}");
                byte[] response = Encoding.UTF8.GetBytes("+PONG\r\n");
                await stream.WriteAsync(response);
            }
            catch (IOException e) when (e.InnerException is SocketException se) // NetworkStream always wraps socket errors in an IOException
            {
                SocketFailureKind failure = SocketFailureClassifier.Classify(se.SocketErrorCode);
                switch (failure)
                {
                    case SocketFailureKind.PeerDisconnected:
                        Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {client.Client.RemoteEndPoint} disconnected abruptly ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))");
                        break;
                    case SocketFailureKind.NetworkError:
                        Console.Error.WriteLine($"{DateTime.UtcNow:O} [WARN] Connection to {client.Client.RemoteEndPoint} lost due to network failure ({se.SocketErrorCode} ({(int)se.SocketErrorCode}))");
                        break;
                    default:
                        Console.Error.WriteLine($"{DateTime.UtcNow:O} [ERROR] Unexpected socket error for {client.Client.RemoteEndPoint}: {se.SocketErrorCode} ({(int)se.SocketErrorCode}) (native {se.NativeErrorCode}){Environment.NewLine}{e}");
                        break;
                }
                break;
            }
        }
        if (count == 0) Console.WriteLine($"{DateTime.UtcNow:O} [INFO] Client {client.Client.RemoteEndPoint} disconnected");
    }
}
catch (SocketException e)
{
    Console.Error.WriteLine("SocketException: {0}", e);
    return 1;
}
