using System.Net.Sockets;
using System.Net;
using System.Text;
using RedisServer.App;

const int port = 6380;
try
{
    using TcpListener server = new TcpListener(IPAddress.Loopback, port);
    server.Start();

    using TcpClient client = await server.AcceptTcpClientAsync();
    Console.WriteLine("Client successfully connected!");

    NetworkStream stream = client.GetStream();

    byte[] buffer = new byte[256];
    while (true)
    {
        int count = await stream.ReadAsync(buffer); // A single read doesn't always correspond to a full command
        if (count == 0) break;
        string data = Encoding.UTF8.GetString(buffer, 0, count);
        data = DebugText.EscapeCrLf(data);
        Console.WriteLine("Received: {0}", data);

        byte[] response = Encoding.UTF8.GetBytes("+PONG\r\n");
        await stream.WriteAsync(response);
    }
    Console.WriteLine("Client disconnected.");
}
catch (SocketException e)
{
    Console.Error.WriteLine("SocketException: {0}", e);
    return 1;
}
return 0;
