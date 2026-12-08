using System.Net.Sockets;
using System.Net;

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
        ClientSession session = new ClientSession(stream, client.Client.RemoteEndPoint);
        _ = session.RunAsync();
    }
}
catch (SocketException e)
{
    Console.Error.WriteLine("SocketException: {0}", e);
    return 1;
}
